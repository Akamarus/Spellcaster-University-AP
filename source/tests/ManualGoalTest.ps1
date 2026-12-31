$ErrorActionPreference='Stop'
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path "$PSScriptRoot/../build/UniversityAP.dll")))
$type=$asm.GetType('UniversityAP.ManualGoal',$true)
$cmd=[Activator]::CreateInstance($type,$true)
$handle=$type.GetMethod('Handle',[Reflection.BindingFlags]'NonPublic,Instance')
$script:sent=0
$send=[Action]{$script:sent++}
$log=[Action[string]]{param($s) $script:msg=$s}
$a=New-Object object
$b=New-Object object
function Test-GoalInput($line,$session,$time,$eligible=$true,$local=$true){
 $r=$handle.Invoke($cmd,@($line,$session,[single]$time,$eligible,'TestSlot',$send,$log))
 if($r -ne $local){throw "routing: $line"}
}
$arm='/forcegoal'
$yes='/forcegoal confirm'
Test-GoalInput $yes $a 0
Test-GoalInput $arm $a 1
if($script:msg -notmatch 'TestSlot.*confirm'){throw 'prompt'}
Test-GoalInput $yes $b 2
Test-GoalInput $arm $a 3
Test-GoalInput $yes $a 63
Test-GoalInput $arm $a 64
Test-GoalInput $yes $a 65 $false
Test-GoalInput $arm $a 66
Test-GoalInput 'hello' $a 67 $true $false
Test-GoalInput $yes $a 68
Test-GoalInput $arm $a 69
Test-GoalInput '/forcegoal typo' $a 70
Test-GoalInput $yes $a 71
Test-GoalInput $arm $a 72
if($script:sent){throw 'unexpected send'}
Test-GoalInput $yes $a 73
Test-GoalInput $yes $a 74
if($script:sent -ne 1){throw 'expected one simulated goal'}
'PASS local routing, prompt, connection switch, expiry, eligibility, cancellation, typo, confirmation, duplicate'
