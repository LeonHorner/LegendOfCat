param([Parameter(Mandatory)][string]$Root)
$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
public static class TaskbarProbe {
 public delegate bool Callback(IntPtr w,IntPtr p);
 [DllImport("user32.dll")] static extern bool EnumWindows(Callback callback,IntPtr p);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr w,uint cmd);
 [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr w,int index);
 public static string[] Inspect(int[] pids) {
   var result=new List<string>();
   EnumWindows((w,p)=>{
     GetWindowThreadProcessId(w,out int pid);
     if(Array.IndexOf(pids,pid)<0||!IsWindowVisible(w))return true;
     long style=GetWindowLongPtr(w,-20).ToInt64();
     bool eligible=(style&0x80)==0 && (GetWindow(w,4)==IntPtr.Zero || (style&0x40000)!=0);
     if(eligible)result.Add(pid+"/"+w);
     return true;
   },IntPtr.Zero);
   return result.ToArray();
 }
}
"@
$rootPath=(Resolve-Path $Root).Path
$info=[Diagnostics.ProcessStartInfo]::new((Join-Path $rootPath 'LegendOfCat.exe'))
$info.UseShellExecute=$false
$info.Environment['LEGENDOFCAT_STARTUP_TRACE']='1'
$info.Environment.Remove('CI') | Out-Null
$log=(Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'LeonHorner/LegendOfCat/startup.log')
$base=if(Test-Path $log){@(Get-Content $log).Count}else{0}
$launcher=[Diagnostics.Process]::Start($info)
$max=0
$last=''
try {
 $timer=[Diagnostics.Stopwatch]::StartNew()
 while($timer.Elapsed.TotalSeconds -lt 120){
  $children=@(Get-Process LegendOfCat -ErrorAction SilentlyContinue|Where-Object {$_.Path -and $_.Path.StartsWith($rootPath+'\',[StringComparison]::OrdinalIgnoreCase)})
  $windows=@([TaskbarProbe]::Inspect([int[]]$children.Id))
  $max=[Math]::Max($max,$windows.Count)
  $state=$windows -join ','
  if($state-ne$last){"Taskbar candidates $($windows.Count): $state";$last=$state}
  $records=@(Get-Content $log -ErrorAction SilentlyContinue|Select-Object -Skip $base)
  if($records-match'Splash closed'){break}
  Start-Sleep -Milliseconds 30
 }
 Start-Sleep -Milliseconds 300
 $children=@(Get-Process LegendOfCat -ErrorAction SilentlyContinue|Where-Object {$_.Path -and $_.Path.StartsWith($rootPath+'\',[StringComparison]::OrdinalIgnoreCase)})
 $windows=@([TaskbarProbe]::Inspect([int[]]$children.Id))
 $records
 "Taskbar candidates after handoff $($windows.Count); maximum during startup $max"
 if($max-gt 1){throw 'Duplicate taskbar windows during startup'}
 if($windows.Count-ne 1){throw 'Expected one taskbar window after handoff'}
 if(!($records-match'menu ready: True')){throw 'Ready handoff missing'}
}finally{
 $game=Get-Process LegendOfCat -ErrorAction SilentlyContinue|Where-Object Path -eq (Join-Path $rootPath 'Game/LegendOfCat.exe')
 if($game){
  [void]$game.CloseMainWindow()
  if(!$game.WaitForExit(10000)){
   $game.Kill($true)
   throw 'Player did not respond to its ordinary close-window command'
  }
 }
 if(!$launcher.WaitForExit(7000)){$launcher.Kill($true)}
}
