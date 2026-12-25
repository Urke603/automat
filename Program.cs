using System;
using System.IO;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Automat;

static class Program
{
    [STAThread] 
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(new Form1()); 
    }
}