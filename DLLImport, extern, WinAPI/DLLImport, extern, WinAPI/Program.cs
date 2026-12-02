using System.Runtime.InteropServices;

namespace DLLImport__extern__WinAPI
{
    //DLLImport, extern, WinAPI

    //https://pinvoke.net/

    internal partial class Program
    {
        //public static bool MessageBeep(uint uType); //CS0501 'Program.MessageBeep(uint)' must declare a body because it is not marked abstract, extern, or partial
        //[DllImport("user32.dll")]
        //public static extern bool MessageBeep(uint uType); //CS0626 Method, operator, or accessor 'Program.MessageBeep(uint)' is marked external and has no attributes on it. Consider adding a DllImport attribute to specify the external implementation.
        //or
        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool MessageBeep(uint uType);

        [DllImport("user32.dll")]
        public static extern bool MessageBep(uint uType); //Note: MUST be exactly the same as the method name in the DLL, otherwise it will throw an EntryPointNotFoundException

        //[DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        //public static extern int MessageBox(IntPtr hwnd, String text, String caption, uint type);
        //or
        [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        public static partial int MessageBox(IntPtr hwnd, string text, string caption, uint type);

        const int delay = 100;

        static void Main(string[] args)
        {
            //https://pinvoke.net/default.aspx/user32.MessageBeep
            /*
                [DllImport("user32.dll")]
                [return: MarshalAs(UnmanagedType.Bool)]
                static extern bool MessageBeep(beepType uType);
            */
            MessageBeep2(0);
            MessageBeep2(0x00);
            MessageBeep2(0x20);
            MessageBeep2(0x30);
            MessageBeep2(0x40);
            //MessageBep(0); //generates the below exception:
            /*
                C# Signature:
                System.EntryPointNotFoundException
                  HResult=0x80131523
                  Message=Unable to find an entry point named 'MessageBep' in DLL 'user32.dll'.
                  Source=DLLImport, extern, WinAPI
                  StackTrace:
                   at DLLImport__extern__WinAPI.Program.MessageBep(UInt32 uType)
                   at DLLImport__extern__WinAPI.Program.Main(String[] args) in C:\Users\kev\source\repos\CodeMonkey_CSharpCourse_10\DLLImport, extern, WinAPI\DLLImport, extern, WinAPI\Program.cs:line 21
            */

            //https://pinvoke.net/default.aspx/user32.MessageBox
            /*
            CURRENTLY, INCORRECT DECLARATION (MessageBoxTimeout not MessageBox)

                C# Signature: 
                [DllImport("user32.dll", SetLastError=true)]
                static extern int MessageBoxTimeout(IntPtr hwnd, String text, String title, uint type, Int16 wLanguageId, Int32 milliseconds);


                C# Signature2:
                [DllImport("user32.dll", SetLastError = true)]
                [return: MarshalAs(UnmanagedType.U4)]
                private static extern uint MessageBoxTimeout(IntPtr hwnd,
                    [MarshalAs(UnmanagedType.LPTStr)]  String text,
                    [MarshalAs(UnmanagedType.LPTStr)] String title,
                    [MarshalAs(UnmanagedType.U4)] uint type,
                    Int16 wLanguageId,
                    Int32 milliseconds);

            FROM CODE MONKEY'S VIDEO:
                C# Signature: 
                [DllImport("user32.dll", SetLastError=true, CharSet=CharSet.Auto)]
                static extern int MessageBox(IntPtr hwnd, String text, String caption, uint type);
            */
            //https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-messagebox

            MessageBox(0, "Hello World!", "Code Monkey", 0);
            MessageBox(0, "Hello World!", "Code Monkey", 0x00000003 | 0x00000040 | 0x00000200); //MB_YESNOCANCEL | MB_ICONINFORMATION | MB_DEFBUTTON3

        }

        public static void MessageBeep2(uint uType)
        {
            MessageBeep(uType);
            Thread.Sleep(delay);
        }
    }
}
