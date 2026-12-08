using Robust.Shared.GameStates;

namespace Content.Shared.CMU14.CorporateRelations;

/// <summary>
///     A Weyland-Yutani machine on the colony that shuts down once the company withdraws.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(CMUWithdrawalLockSystem))]
public sealed partial class CMUWithdrawalLockComponent : Component
{
    [DataField, AutoNetworkedField]
    public bool Locked;

    [DataField]
    public LocId LockedPopup = "cmu-withdrawal-locked";
}
