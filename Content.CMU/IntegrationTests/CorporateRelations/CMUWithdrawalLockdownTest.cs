using System.Linq;
using Content.Server.CMU14.Chemistry.Research;
using Content.Server.CMU14.CorporateRelations;
using Content.Server.Station.Systems;
using Content.Shared.CMU14.CorporateRelations;
using Content.Shared.GameTicking;
using Content.Shared.UserInterface;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.CMU14.CorporateRelations;

/// <summary>
///     Once WY withdraws its machines on the colony shut down, no more WY staff can join, and its
///     research records go with it.
/// </summary>
[TestFixture]
[TestOf(typeof(CMUWithdrawalLockdownSystem))]
public sealed class CMUWithdrawalLockdownTest
{
    private static readonly string[] Machines =
    {
        "AU14CorporateConsole",
        "AU14CorporateASRSConsole",
        "RMCOverwatchConsoleWeYa",
        "ColMarTechWardrobeCorp",
        "CMUCorporateDivisionVendor",
        "CMUCorporateMarketsTerminal",
        "CMUMonitorCameraColonyWEYU",
    };

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: CMUWithdrawalLockdownTestStation
  components:
  - type: StationJobs
    availableJobs: {}
";

    [Test]
    public async Task WithdrawalShutsDownWYOnTheColony()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        await server.WaitAssertion(() =>
        {
            var entities = server.EntMan;
            entities.EventBus.RaiseEvent(EventSource.Local, new RoundRestartCleanupEvent());
            var relations = server.System<CMUCorporateRelationsSystem>();
            var stationJobs = server.System<StationJobsSystem>();
            var research = server.System<ServerResearchDataTerminalSystem>();

            var user = entities.SpawnEntity("CMMobHuman", map.GridCoords);
            var machines = Machines.Select(id => entities.SpawnEntity(id, map.GridCoords)).ToList();
            var colonyTerminal = entities.SpawnEntity("CMUResearchDataTerminalColony", map.GridCoords);
            var station = entities.SpawnEntity("CMUWithdrawalLockdownTestStation", MapCoordinates.Nullspace);
            stationJobs.TrySetJobSlot(station, "AU14JobWYGuard", 5, createSlot: true);
            stationJobs.TrySetJobSlot(station, "CMUJobCorporateExecutive", 3, createSlot: true);
            stationJobs.TrySetJobSlot(station, "AU14JobCivilianMiner", 4, createSlot: true);

            var corporate = research.GetResearch(ServerResearchDataTerminalSystem.CorporateFaction);
            corporate.PickedContracts.Add("CMUTestContract");
            corporate.LastPick = "synthesis notes";
            corporate.LastPickName = "Test";
            research.GetResearch("colony").PickedContracts.Add("CMUTestColonyContract");

            try
            {
                foreach (var machine in machines)
                    Assert.That(entities.GetComponent<CMUWithdrawalLockComponent>(machine).Locked, Is.False, $"{entities.ToPrettyString(machine)} was shut before the withdrawal.");

                relations.Withdraw();

                var jobs = stationJobs.GetJobs(station);
                Assert.Multiple(() =>
                {
                    foreach (var machine in machines)
                    {
                        Assert.That(entities.GetComponent<CMUWithdrawalLockComponent>(machine).Locked, $"{entities.ToPrettyString(machine)} didn't lock.");
                        Assert.That(OpenCancelled(machine), Is.True, $"{entities.ToPrettyString(machine)} still opens after the withdrawal.");
                    }

                    Assert.That(OpenCancelled(colonyTerminal), Is.False, "The withdrawal shut a colony machine.");

                    Assert.That(jobs["AU14JobWYGuard"], Is.Zero, "WY guards can still join.");
                    Assert.That(jobs["CMUJobCorporateExecutive"], Is.Zero, "Office workers can still join.");
                    Assert.That(jobs["AU14JobCivilianMiner"], Is.EqualTo(4), "The withdrawal closed a colony job.");

                    Assert.That(corporate.PickedContracts, Is.Empty, "WY's contracts survived the withdrawal.");
                    Assert.That(corporate.LastPick, Is.Empty);
                    Assert.That(research.GetResearch("colony").PickedContracts, Is.Not.Empty, "The colony's research was wiped.");
                });
            }
            finally
            {
                foreach (var machine in machines)
                    entities.DeleteEntity(machine);
                entities.DeleteEntity(colonyTerminal);
                entities.DeleteEntity(station);
                entities.DeleteEntity(user);
                entities.EventBus.RaiseEvent(EventSource.Local, new RoundRestartCleanupEvent());
            }

            bool OpenCancelled(EntityUid target)
            {
                var attempt = new ActivatableUIOpenAttemptEvent(user, true);
                entities.EventBus.RaiseLocalEvent(target, attempt);
                return attempt.Cancelled;
            }
        });
        await pair.CleanReturnAsync();
    }
}
