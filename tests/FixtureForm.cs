using System;
using System.Windows.Forms;

// Never count incidental desktop keyboard input as a UI Automation invocation.
sealed class FixtureForm : Form {
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        Keys key=keyData & Keys.KeyCode;
        if(key==Keys.Enter || key==Keys.Space){
            Console.WriteLine("Fixture ignored keyboard activation");
            return true;
        }
        return base.ProcessCmdKey(ref msg,keyData);
    }
}
