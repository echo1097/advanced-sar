using SeaPower;

namespace AdvancedSar
{
    internal static partial class SarOrders
    {
        private const double recoveryGraceSeconds = 5 * 60;

        private static bool redirectedFromHome(Order order, ObjectBase home)
        {
            if (order == null || order.OrderType == Order.Type.None)
                return false;

            return order.OrderType != Order.Type.ReturnToBase || (order.TargetUnit != null && order.TargetUnit != home);
        }

        private static bool isPendingLaunch(FlightDeck deck, PendingLaunchTask pending)
        {
            return !pending._isCancelled && pending.LaunchCount > 0 &&
                !deck._flightDeckTasksToRemove.Contains(pending) &&
                (deck.FlightDeckTasks.Contains(pending) || deck._flightDeckTasksToAdd.Contains(pending));
        }

        private static bool matchesRecovery(Recovery recovery, FlightDeckTask task)
        {
            if (task._isCancelled || recovery.deck._flightDeckTasksToRemove.Contains(task))
                return false;

            if (recovery.helicopter != null)
                return task.Vehicle == recovery.helicopter && (!recovery.awaitingLaunch || task is LaunchTask);

            return task is CoolDownTask cooldown && recovery.recoveryId != null &&
                cooldown.RecoveryId == recovery.recoveryId;
        }

        private static bool hasRecoveryTask(Recovery recovery)
        {
            foreach (var task in recovery.deck.FlightDeckTasks)
            {
                if (matchesRecovery(recovery, task))
                    return true;
            }

            foreach (var task in recovery.deck._flightDeckTasksToAdd)
            {
                if (matchesRecovery(recovery, task))
                    return true;
            }
            return false;
        }

        private static bool isApproachingHome(Recovery recovery)
        {
            double distance = GeoPosition.HaversineDistanceNmi(recovery.helicopter.getGeoPosition(),
                recovery.home.getGeoPosition());
            if (!double.IsFinite(distance) || distance > recovery.lastHomeDistance - approachProgressNmi)
                return false;

            recovery.lastHomeDistance = distance;
            return true;
        }

        private static void checkBlockedRecovery(int index)
        {
            var recovery = recoveries[index];
            double now = GameTime.missionElapsedTime;
            if (!recovery.blockedSince.HasValue || now < recovery.blockedSince.Value)
                recovery.blockedSince = now;

            if (now - recovery.blockedSince.Value < recoveryGraceSeconds)
                return;

            removeRecovery(index, true);
            var unit = recovery.helicopter != null ? recovery.helicopter : recovery.home;
            const string message = "SAR ended. Recovery or relaunch stalled.";
            unit.ShowOrderFeedback(message, 5f);
            reportStatus(unit, message);
        }
    }
}
