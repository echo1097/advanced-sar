using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection.Emit;
using HarmonyLib;
using SeaPower;

namespace AdvancedSar
{
    internal static partial class SarOrders
    {
        [HarmonyPatch(typeof(SaveLoadManager), "WriteWaypoints")]
        private static class SarSavePatch
        {
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var tasks = AccessTools.Field(typeof(UserRootNode), nameof(UserRootNode.TaskViewModels));
                var filter = AccessTools.Method(typeof(SarSavePatch), nameof(getTasksToSave));
                foreach (var instruction in instructions)
                {
                    yield return instruction;
                    if (instruction.LoadsField(tasks))
                    {
                        yield return new CodeInstruction(OpCodes.Ldarg_0);
                        yield return new CodeInstruction(OpCodes.Ldarg_1);
                        yield return new CodeInstruction(OpCodes.Ldarg_2);
                        yield return new CodeInstruction(OpCodes.Call, filter);
                    }
                }
            }

            private static ObservableCollection<ITaskViewModel> getTasksToSave(
                ObservableCollection<ITaskViewModel> tasks, IniHandler save, ObjectBase unit, string section)
            {
                if (!(unit is Helicopter helicopter))
                    return tasks;

                var assignment = findAssignment(helicopter);
                if (assignment == null || !hasUnchangedWaypoint(assignment))
                    return tasks;

                if (assignment.savedAltitude is float altitude && isPickupAltitudeLocked(assignment.stage) &&
                    helicopter.DesiredAltitude.Value == (float)assignment.destination._height)
                    save.writeValue(section, "DesiredAltitude", Utils.unityHeightToFeet(altitude).ToString("0"));

                var savedTasks = new ObservableCollection<ITaskViewModel>();
                foreach (var task in tasks)
                {
                    if (!ReferenceEquals(task?.Task, assignment.waypoint))
                        savedTasks.Add(task);
                }
                return savedTasks;
            }
        }
    }
}
