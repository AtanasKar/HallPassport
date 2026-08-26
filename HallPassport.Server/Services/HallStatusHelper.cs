using HallPassport.Server.Models;

namespace HallPassport.Server.Services;

public static class HallStatusHelper
{
    public static bool IsRestrictionActive(HallStatusRestriction restriction, DateTime at)
    {
        return restriction.StartDate <= at
            && (restriction.EndDate is null || restriction.EndDate >= at);
    }

    public static void RefreshOperationalStatus(Hall hall, IEnumerable<HallStatusRestriction> restrictions)
    {
        var now = DateTime.Now;
        var hasActive = restrictions.Any(r => IsRestrictionActive(r, now));

        if (hasActive)
        {
            hall.Status = HallStatus.TemporarilyUnavailable;
            return;
        }

        if (hall.Status == HallStatus.TemporarilyUnavailable)
            hall.Status = HallStatus.Free;
    }
}
