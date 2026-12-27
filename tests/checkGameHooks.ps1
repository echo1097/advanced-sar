param(
    [string]$gameDir = "${env:ProgramFiles(x86)}\Steam\steamapps\common\Sea Power",
    [string]$modPath = "$PSScriptRoot\..\dist\AdvancedSAR\AdvancedSar.dll"
)

$ErrorActionPreference = "Stop"

if ($PSVersionTable.PSEdition -ne "Desktop") {
    $windowsPowerShell = "$env:WINDIR\System32\WindowsPowerShell\v1.0\powershell.exe"
    & $windowsPowerShell -NoProfile -NonInteractive -File $PSCommandPath -gameDir $gameDir -modPath $modPath
    exit $LASTEXITCODE
}

$game = [Reflection.Assembly]::LoadFrom("$gameDir\Sea Power_Data\Managed\Seapower-Scripts.dll")
$mod = [Reflection.Assembly]::LoadFrom($modPath)
$null = [Reflection.Assembly]::LoadFrom("$gameDir\BepInEx\core\0Harmony.dll")
$flags = [Reflection.BindingFlags]"Public,NonPublic,Static,Instance"
$readInstructions = [HarmonyLib.PatchProcessor].GetMethod("GetOriginalInstructions", [type[]]@(
    [Reflection.MethodBase],
    [Reflection.Emit.ILGenerator].MakeByRefType()
))

function testGameHook($gameClass, $methodName, $patchClass, [string[]]$expectedCalls) {
    $original = $game.GetType("SeaPower.$gameClass", $true).GetMethod($methodName, $flags)
    $patch = $mod.GetType("AdvancedSar.SarOrders+$patchClass", $true).GetMethod("Transpiler", $flags)
    if (!$original -or !$patch) {
        throw "Could not find $gameClass.$methodName or $patchClass.Transpiler"
    }

    $instructions = $readInstructions.Invoke($null, @($original, $null))
    $patched = $patch.Invoke($null, (,$instructions))
    $calls = foreach ($instruction in $patched) {
        if ($instruction.opcode -eq [Reflection.Emit.OpCodes]::Call -and
            $instruction.operand.DeclaringType -eq $patch.DeclaringType) {
            $instruction.operand.Name
        }
    }

    if (($calls -join ",") -ne ($expectedCalls -join ",")) {
        throw "$gameClass.$methodName expected $($expectedCalls -join ', ') but found $($calls -join ', ')"
    }
    Write-Output "Passed $gameClass.$methodName ($($calls -join ', '))"
}

testGameHook ObjectBase CheckForRaftPickUp SarPickupPatch @("canPickUp", "getPickupRafts")
testGameHook SaveLoadManager WriteWaypoints SarSavePatch @("getTasksToSave")
testGameHook HelicopterLanding onFixedUpdate SarTouchdownPatch @("handleTouchdown")
