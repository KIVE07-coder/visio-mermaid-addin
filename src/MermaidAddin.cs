using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Reflection;

[ComImport, Guid("B65AD801-ABAF-11D0-BB8B-00A0C90F2744"), TypeLibType(4160), InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface IDTExtensibility2 {
 [DispId(1)] void OnConnection([MarshalAs(UnmanagedType.IDispatch)] object app,int mode,[MarshalAs(UnmanagedType.IDispatch)] object addin,[In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType=VarEnum.VT_VARIANT)] ref Array custom);
 [DispId(2)] void OnDisconnection(int mode,[In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType=VarEnum.VT_VARIANT)] ref Array custom);
 [DispId(3)] void OnAddInsUpdate([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType=VarEnum.VT_VARIANT)] ref Array custom);
 [DispId(4)] void OnStartupComplete([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType=VarEnum.VT_VARIANT)] ref Array custom);
 [DispId(5)] void OnBeginShutdown([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType=VarEnum.VT_VARIANT)] ref Array custom);
}
[ComVisible(true), Guid("000C0396-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface IRibbonExtensibility { [DispId(1)] string GetCustomUI(string ribbonID); }

[ComVisible(true), Guid("62B3C4DB-8582-4213-A43B-EC557F34B3DF"), ProgId("LocalMermaid.VisioAddin"), ClassInterface(ClassInterfaceType.AutoDispatch)]
public class MermaidAddin : IDTExtensibility2, IRibbonExtensibility {
 object application; Editor editor;
 public void OnConnection(object app,int mode,object addin,ref Array custom){application=app;Log("Connected");}
 public void OnDisconnection(int mode,ref Array custom){if(editor!=null)editor.Close();application=null;}
 public void OnAddInsUpdate(ref Array custom){} public void OnStartupComplete(ref Array custom){} public void OnBeginShutdown(ref Array custom){}
 public string GetCustomUI(string id){return "<customUI xmlns='http://schemas.microsoft.com/office/2009/07/customui'><ribbon><tabs><tab id='LocalMermaidTab' label='Mermaid'><group id='MermaidGroup' label='免费本地生图'><button id='MermaidOpen' label='Mermaid 生图' size='large' imageMso='DiagramInsert' onAction='OpenEditor' screentip='粘贴 Mermaid 流程图代码，生成可编辑的 Visio 图形'/><button id='MermaidEdit' label='编辑本页代码' imageMso='EditDocument' onAction='EditPage'/><button id='MermaidAbout' label='使用说明' imageMso='Help' onAction='About'/></group></tab></tabs></ribbon></customUI>";}
 public void OpenEditor(object control){try {if(editor==null||editor.IsDisposed)editor=new Editor(application);editor.Show();editor.BringToFront();}catch(Exception e){MessageBox.Show(e.Message,"Mermaid");Log(e.ToString());}}
 public void EditPage(object control){OpenEditor(control);try{dynamic app=application;string f=app.ActivePage.PageSheet.CellsU["User.MermaidSource"].ResultStr[0];editor.SetCode(Encoding.UTF8.GetString(Convert.FromBase64String(f)));}catch{MessageBox.Show("当前页面没有保存的 Mermaid 源代码。","Mermaid");}}
 public void About(object control){MessageBox.Show("Mermaid 本地生图 1.0\n免费、离线；支持 flowchart / graph。\n\n1. 点击 Mermaid 生图，粘贴代码。\n2. 选择在当前文档新建页，或新建文档。\n3. 生成后可直接移动节点、修改文字。\n4. 编辑本页代码可读取源代码并重新生成到新页。\n\n支持中文、分支、循环、子图；不执行 Mermaid 点击脚本。\n本版使用统一样式；不还原自定义 CSS、图标和交互。\n时序图、类图等类型暂不支持。\n\n底层 Mermaid 11.12.2（MIT）。","使用说明");}
 public static string Root {get{return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);}}
 public static string TaskRoot {get{return Directory.GetParent(Directory.GetParent(Root).FullName).FullName;}}
 public static void Log(string s){try{File.AppendAllText(Path.Combine(TaskRoot,"work","plugin.log"),DateTime.Now+" "+s+Environment.NewLine);}catch{}}
}
[ComVisible(false)]
public class Editor : Form {
 object application; TextBox code; Button generate; Label status; CheckBox newDoc;
 public Editor(object app){application=app;Text="Mermaid 生图 · 免费本地版";Width=850;Height=650;StartPosition=FormStartPosition.CenterScreen;Font=new Font("Microsoft YaHei UI",10);MinimumSize=new Size(650,450);
  var top=new Label{Text="粘贴 Mermaid 流程图代码（flowchart / graph），生成可编辑形状和连接线。",Dock=DockStyle.Top,Height=40,Padding=new Padding(10)};Controls.Add(top);
  code=new TextBox{Multiline=true,AcceptsTab=true,AcceptsReturn=true,ScrollBars=ScrollBars.Both,WordWrap=false,Dock=DockStyle.Fill,Font=new Font("Consolas",12)};Controls.Add(code);code.BringToFront();
  var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=92,Padding=new Padding(10),WrapContents=true};Controls.Add(bottom);
  generate=new Button{Text="生成到新页面",AutoSize=true,Height=34};generate.Click+=Generate;bottom.Controls.Add(generate);
  newDoc=new CheckBox{Text="新建独立文档",AutoSize=true,Margin=new Padding(20,8,8,8)};bottom.Controls.Add(newDoc);
  var load=new Button{Text="打开代码…",AutoSize=true};load.Click+=(s,e)=>{using(var d=new OpenFileDialog{Filter="Mermaid 代码|*.mmd;*.mermaid;*.txt;*.md|所有文件|*.*"}){if(d.ShowDialog(this)==DialogResult.OK)code.Text=File.ReadAllText(d.FileName);}};bottom.Controls.Add(load);
  var save=new Button{Text="保存代码…",AutoSize=true};save.Click+=(s,e)=>{using(var d=new SaveFileDialog{Filter="Mermaid 代码|*.mmd",InitialDirectory=Path.Combine(MermaidAddin.TaskRoot,"outputs"),FileName="流程图.mmd"}){if(d.ShowDialog(this)==DialogResult.OK)File.WriteAllText(d.FileName,code.Text,new UTF8Encoding(false));}};bottom.Controls.Add(save);
  status=new Label{Text="生成会新增页面；本页源代码会随 Visio 文档一起保存。",AutoSize=true,Margin=new Padding(3,10,3,0)};bottom.SetFlowBreak(save,true);bottom.Controls.Add(status);
  var last=Path.Combine(MermaidAddin.TaskRoot,"work","last.mmd");code.Text=File.Exists(last)?File.ReadAllText(last):"flowchart TD\r\n  A[开始] --> B{校验是否通过？}\r\n  B -->|是| C[生成消息]\r\n  B -->|否| D[修正配置]\r\n  D --> B\r\n  C --> E([结束])";
 }
 public void SetCode(string text){code.Text=text;}
 async void Generate(object sender,EventArgs args){string source=code.Text;bool separate=newDoc.Checked;if(string.IsNullOrWhiteSpace(source)){status.Text="请先输入代码。";return;}generate.Enabled=false;status.Text="正在本地解析和布局…";
  string token=Guid.NewGuid().ToString("N"),work=Path.Combine(MermaidAddin.TaskRoot,"work");string input=Path.Combine(work,token+".mmd"),output=Path.Combine(work,token+".json");
  try{File.WriteAllText(input,source,new UTF8Encoding(false));File.WriteAllText(Path.Combine(work,"last.mmd"),source,new UTF8Encoding(false));
   await Task.Run(()=>Render(input,output));
   dynamic app=application;dynamic doc;if(separate||app.Documents.Count==0)doc=app.Documents.Add("");else doc=app.ActiveDocument;
   dynamic page=doc.Pages.Add();page.Name="Mermaid "+DateTime.Now.ToString("HHmmss");
   int scope=app.BeginUndoScope("Mermaid 生图");try{Draw(application,page,File.ReadAllText(output),source);app.EndUndoScope(scope,true);}catch{app.EndUndoScope(scope,false);page.Delete(0);throw;}
   app.ActiveWindow.Page=page;app.ActiveWindow.ViewFit=1;status.Text="已生成，可在 Visio 中编辑。请保存文档以保留源代码。";
  }catch(Exception e){status.Text="生成失败，原有页面未修改。";MermaidAddin.Log(e.ToString());MessageBox.Show(this,e.Message,"Mermaid 生图失败",MessageBoxButtons.OK,MessageBoxIcon.Information);}finally{generate.Enabled=true;try{File.Delete(input);File.Delete(output);}catch{}}
 }
 public static void Render(string input,string output){var pi=new ProcessStartInfo{FileName=Path.Combine(MermaidAddin.Root,"runtime","node.exe"),Arguments="\""+Path.Combine(MermaidAddin.Root,"render.cjs")+"\" \""+input+"\" \""+output+"\"",WorkingDirectory=MermaidAddin.Root,UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true,StandardErrorEncoding=Encoding.UTF8};pi.EnvironmentVariables["TEMP"]=Path.Combine(MermaidAddin.TaskRoot,"work","tmp");pi.EnvironmentVariables["TMP"]=pi.EnvironmentVariables["TEMP"];using(var p=Process.Start(pi)){var error=p.StandardError.ReadToEndAsync();var stdout=p.StandardOutput.ReadToEndAsync();if(!p.WaitForExit(60000)){p.Kill();throw new Exception("布局超时，请缩小图形规模后重试。");}Task.WaitAll(error,stdout);if(p.ExitCode!=0)throw new Exception(error.Result);}}
 static double N(Dictionary<string,object> d,string k){return Convert.ToDouble(d[k]);}
 static string S(Dictionary<string,object> d,string k){return d.ContainsKey(k)&&d[k]!=null?d[k].ToString():"";}
 static void F(dynamic shape,string cell,string formula){shape.CellsU[cell].FormulaU=formula;}
 static string Num(double v){return v.ToString("0.######",System.Globalization.CultureInfo.InvariantCulture);}
 public static void Draw(object application,object target,string json,string source){dynamic app=application;dynamic page=target;var js=new JavaScriptSerializer{MaxJsonLength=4000000};var data=js.Deserialize<Dictionary<string,object>>(json);var nodes=(System.Collections.IList)data["nodes"];var groups=(System.Collections.IList)data["groups"];var edges=(System.Collections.IList)data["edges"];double minX=0,minY=0,maxX=0,maxY=0;foreach(object item in nodes){var n=(Dictionary<string,object>)item;minX=Math.Min(minX,N(n,"x"));minY=Math.Min(minY,N(n,"y"));maxX=Math.Max(maxX,N(n,"x")+N(n,"w"));maxY=Math.Max(maxY,N(n,"y")+N(n,"h"));}foreach(object item in groups){var n=(Dictionary<string,object>)item;maxX=Math.Max(maxX,N(n,"x")+N(n,"w"));maxY=Math.Max(maxY,N(n,"y")+N(n,"h"));}
  double scale=1.0/96.0,margin=.5;F(page.PageSheet,"PageWidth",Num((maxX-minX)*scale+1)+" in");F(page.PageSheet,"PageHeight",Num((maxY-minY)*scale+1)+" in");var shapes=new Dictionary<string,object>();
  foreach(object item in groups){var n=(Dictionary<string,object>)item;double l=(N(n,"x")-minX)*scale+margin,t=(maxY-N(n,"y"))*scale+margin,w=N(n,"w")*scale,h=N(n,"h")*scale;dynamic sh=page.DrawRectangle(l,t-h,l+w,t);sh.Text=S(n,"label");F(sh,"FillForegnd","RGB(248,250,252)");F(sh,"LineColor","RGB(148,163,184)");F(sh,"VerticalAlign","0");F(sh,"Para.HorzAlign","0");F(sh,"Char.Size","10 pt");sh.SendToBack();}
  foreach(object item in nodes){var n=(Dictionary<string,object>)item;string kind=S(n,"shape");double l=(N(n,"x")-minX)*scale+margin,t=(maxY-N(n,"y"))*scale+margin,w=N(n,"w")*scale,h=N(n,"h")*scale;dynamic sh;
   if(kind=="diamond"||kind=="question"){var points=new double[]{l+w/2,t,l+w,t-h/2,l+w/2,t-h,l,t-h/2,l+w/2,t};sh=page.DrawPolyline(points,0);}
   else if(kind=="circle"||kind=="doublecircle"||kind=="ellipse")sh=page.DrawOval(l,t-h,l+w,t);
   else {sh=page.DrawRectangle(l,t-h,l+w,t);if(kind=="rounded"||kind=="stadium")F(sh,"Rounding",Num(Math.Min(w,h)*.22)+" in");}
   sh.Text=S(n,"label");F(sh,"FillForegnd",kind=="diamond"?"RGB(255,247,224)":"RGB(235,243,255)");F(sh,"LineColor","RGB(66,94,135)");F(sh,"LineWeight","1 pt");F(sh,"Char.Size","11 pt");F(sh,"Char.Color","RGB(25,38,58)");F(sh,"Para.HorzAlign","1");F(sh,"VerticalAlign","1");sh.NameU="Mermaid_"+S(n,"id");shapes[S(n,"id")]=sh;
  }
  foreach(object item in edges){var e=(Dictionary<string,object>)item;if(!shapes.ContainsKey(S(e,"from"))||!shapes.ContainsKey(S(e,"to")))continue;dynamic a=shapes[S(e,"from")],b=shapes[S(e,"to")];dynamic line=page.Drop(app.ConnectorToolDataObject,0,0);line.CellsU["BeginX"].GlueTo(a.CellsU["PinX"]);line.CellsU["EndX"].GlueTo(b.CellsU["PinX"]);line.Text=S(e,"label");F(line,"LineColor","RGB(71,85,105)");F(line,"LineWeight","1 pt");F(line,"Char.Size","9 pt");F(line,"EndArrow",S(e,"type").Contains("point")?"4":"0");if(S(e,"type").StartsWith("double"))F(line,"BeginArrow","4");if(S(e,"stroke")=="dotted")F(line,"LinePattern","2");if(S(e,"stroke")=="thick")F(line,"LineWeight","2 pt");}
  if(page.PageSheet.CellExistsU["User.MermaidSource",0]==0)page.PageSheet.AddNamedRow(242,"MermaidSource",0);F(page.PageSheet,"User.MermaidSource","\""+Convert.ToBase64String(Encoding.UTF8.GetBytes(source))+"\"");
 }
}
