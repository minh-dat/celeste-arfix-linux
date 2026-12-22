// Patcher orig.exe fix.dll out.exe searchdir
using System; using System.IO; using System.Linq; using Mono.Cecil; using Mono.Cecil.Cil;
static class P { static int Main(string[] a) {
  var r = new DefaultAssemblyResolver(); r.AddSearchDirectory(a[3]);
  var m = ModuleDefinition.ReadModule(a[0], new ReaderParameters { AssemblyResolver = r });
  var fix = ModuleDefinition.ReadModule(a[1], new ReaderParameters { AssemblyResolver = r });
  var boot = m.Import(fix.Types.Single(t => t.FullName == "CelesteARFix.Boot").Methods.Single(x => x.Name == "Start"));
  var main = m.EntryPoint;
  var run = main.Body.Instructions.Single(i => i.Operand is MethodReference && ((MethodReference)i.Operand).Name == "RunWithLogging");
  // the engine instance is already on the stack here; a static void call leaves it alone
  main.Body.GetILProcessor().InsertBefore(run, Instruction.Create(OpCodes.Call, boot));
  m.Write(a[2]);
  return 0; } }
