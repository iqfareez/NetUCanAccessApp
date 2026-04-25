using NetUCanAccessApp.Lib;

namespace NetUCanAccessApp;

class Program
{
    static void Main(string[] args)
    {
        // load ucanaccess dll
        ikvm.runtime.Startup.addBootClassPathAssembly(System.Reflection.Assembly.Load("ucanaccess"));
        
        // if app cannot run properly, you may try to uncomment this line
        // java.lang.Thread.currentThread().setContextClassLoader(java.lang.ClassLoader.getSystemClassLoader());
        
        // Start access export
        AccessExporter.ExportFile();
    }
}