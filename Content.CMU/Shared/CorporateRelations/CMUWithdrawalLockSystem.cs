using Content.Shared.Popups;
using Content.Shared.UserInterface;

namespace Content.Shared.CMU14.CorporateRelations;

public sealed class CMUWithdrawalLockSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedUserInterfaceSystem _ui = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<CMUWithdrawalLockComponent, ActivatableUIOpenAttemptEvent>(OnOpenAttempt);
        SubscribeLocalEvent<CMUWithdrawalLockComponent, BoundUserInterfaceMessageAttempt>(OnMessageAttempt);
    }

    /// <summary>
    ///     Shuts every Weyland-Yutani machine on the colony down and closes any of them left open.
    /// </summary>
    public void LockAll()
    {
        var query = EntityQueryEnumerator<CMUWithdrawalLockComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.Locked)
                continue;

            comp.Locked = true;
            Dirty(uid, comp);
            _ui.CloseUis(uid);
        }
    }

    private void OnOpenAttempt(Entity<CMUWithdrawalLockComponent> ent, ref ActivatableUIOpenAttemptEvent args)
    {
        if (args.Cancelled || !ent.Comp.Locked)
            return;

        args.Cancel();
        if (!args.Silent)
            _popup.PopupClient(Loc.GetString(ent.Comp.LockedPopup), ent, args.User);
    }

    // Server-side backstop for a client that skips the open check.
    private void OnMessageAttempt(Entity<CMUWithdrawalLockComponent> ent, ref BoundUserInterfaceMessageAttempt args)
    {
        if (!args.Cancelled && ent.Comp.Locked)
            args.Cancel();
    }
}
