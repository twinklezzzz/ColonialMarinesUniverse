using System.Linq;
using Content.Server.Station.Components;
using Content.Server.Station.Systems;
using Content.Shared.CMU14.CorporateRelations;
using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Server.CMU14.CorporateRelations;

/// <summary>
///     Raised once Weyland-Yutani has pulled out of the colony.
/// </summary>
[ByRefEvent]
public readonly record struct CMUCorporateWithdrawnEvent;

/// <summary>
///     When WY withdraws, its machines on the colony shut down and nobody else can join as WY staff.
/// </summary>
public sealed class CMUWithdrawalLockdownSystem : EntitySystem
{
    [Dependency] private CMUWithdrawalLockSystem _lock = default!;
    [Dependency] private StationJobsSystem _stationJobs = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<CMUCorporateWithdrawnEvent>(OnWithdrawn);
    }

    private void OnWithdrawn(ref CMUCorporateWithdrawnEvent args)
    {
        _lock.LockAll();
        CloseCorporateJobs();
    }

    private void CloseCorporateJobs()
    {
        var query = EntityQueryEnumerator<StationJobsComponent>();
        while (query.MoveNext(out var station, out var jobs))
        {
            foreach (var job in _stationJobs.GetJobs(station, jobs).Keys.ToList())
            {
                if (_prototypes.TryIndex(job, out var proto) &&
                    string.Equals(proto.RoundForce, CMUCorporateRelationsSystem.CompanyForce, StringComparison.OrdinalIgnoreCase))
                {
                    _stationJobs.TrySetJobSlot(station, job, 0, stationJobs: jobs);
                }
            }
        }
    }
}
