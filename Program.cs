using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
static class Program {
 [STAThread] static void Main(){ApplicationConfiguration.Initialize(); Application.Run(new MainForm());}
}
class MainForm:Form {
 string sdk=Environment.GetEnvironmentVariable("ANDROID_HOME")??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Android","Sdk");
 ComboBox avd=new(){DropDownStyle=ComboBoxStyle.DropDownList}; NumericUpDown ram=new(){Minimum=1024,Maximum=8192,Value=4096,Increment=512}; NumericUpDown cpu=new(){Minimum=1,Maximum=4,Value=2}; TextBox log=new(){Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill};
 string Emu=>Path.Combine(sdk,"emulator","emulator.exe"); string Adb=>Path.Combine(sdk,"platform-tools","adb.exe");
 MainForm Dummy()=>this;
 public MainForm(){Text="Smart Android Emulator"; Width=1000;Height=720;BackColor=Color.FromArgb(238,242,247);Font=new Font("Segoe UI",11);
 var side=new FlowLayoutPanel{Dock=DockStyle.Left,Width=270,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(16),BackColor=Color.White,AutoScroll=true};
 Controls.Add(log);Controls.Add(side);
 side.Controls.Add(new Label{Text="DEVICE MANAGER",AutoSize=true}); avd.Width=220;side.Controls.Add(avd);
 side.Controls.Add(new Label{Text="CPU cores",AutoSize=true});side.Controls.Add(cpu);side.Controls.Add(new Label{Text="RAM (MB)",AutoSize=true});side.Controls.Add(ram);
 Add("SDK folder",async()=>{using var d=new FolderBrowserDialog();if(d.ShowDialog()==DialogResult.OK){sdk=d.SelectedPath;await RefreshDevices();}});
 Add("Refresh devices",RefreshDevices);
 Add("Start Android",()=>{if(avd.SelectedItem==null)throw new Exception("Select an existing AVD first.");Process.Start(new ProcessStartInfo(Emu){UseShellExecute=false,ArgumentList={"-avd",avd.SelectedItem.ToString()!,"-memory",ram.Value.ToString(),"-cores",cpu.Value.ToString()}});return Task.CompletedTask;});
 Add("Install APK",async()=>{using var d=new OpenFileDialog{Filter="Android APK|*.apk"};if(d.ShowDialog()==DialogResult.OK)await Run(Adb,"-e","install","-r",d.FileName);});
 Add("Installed apps",async()=>{await Run(Adb,"-e","shell","pm","list","packages","-3");});
 Add("Stop Android",async()=>{await Run(Adb,"-e","emu","kill");});
 Shown+=async(_,_)=>{try{await RefreshDevices();}catch(Exception e){log.AppendText(e.Message);}};
 void Add(string title,Func<Task> action){var b=new Button{Text=title,Width=220,Height=40,FlatStyle=FlatStyle.Flat};b.Click+=async(_,_)=>{b.Enabled=false;try{await action();}catch(Exception e){log.AppendText(e.Message+Environment.NewLine);}finally{b.Enabled=true;}};side.Controls.Add(b);}
 }
 async Task RefreshDevices(){var s=await Run(Emu,"-list-avds");avd.Items.Clear();foreach(var a in s.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))avd.Items.Add(a.Trim());if(avd.Items.Count>0)avd.SelectedIndex=0;}
 async Task<string> Run(string exe,params string[] args){if(!File.Exists(exe))throw new Exception("Android SDK component missing: "+exe);var p=new ProcessStartInfo(exe){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,CreateNoWindow=true};foreach(var a in args)p.ArgumentList.Add(a);using var proc=Process.Start(p)!;var output=proc.StandardOutput.ReadToEndAsync();var error=proc.StandardError.ReadToEndAsync();await proc.WaitForExitAsync();var s=await output;log.AppendText(s+await error+Environment.NewLine);if(proc.ExitCode!=0)throw new Exception("Command failed: "+proc.ExitCode);return s;}
}