<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmmenu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.PrelimsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegistrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BasicCalculatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AgeEvaluatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GradingCalculToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrderFormToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ListViewControlToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MIDTERMSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PREFINALSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FINALSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EXITToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.stsmenu = New System.Windows.Forms.StatusStrip()
        Me.stsusername = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ststimer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Datetime = New System.Windows.Forms.Timer(Me.components)
        Me.FormDisplayPanel = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.stsmenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DarkRed
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1366, 44)
        Me.Panel1.TabIndex = 0
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft YaHei UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.Control
        Me.Label11.Location = New System.Drawing.Point(12, 9)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(288, 26)
        Me.Label11.TabIndex = 55
        Me.Label11.Text = "College of Computer Studies"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PrelimsToolStripMenuItem, Me.MIDTERMSToolStripMenuItem, Me.PREFINALSToolStripMenuItem, Me.FINALSToolStripMenuItem, Me.EXITToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 44)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1366, 36)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'PrelimsToolStripMenuItem
        '
        Me.PrelimsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistrationToolStripMenuItem, Me.BasicCalculatorToolStripMenuItem, Me.AgeEvaluatorToolStripMenuItem, Me.GradingCalculToolStripMenuItem, Me.OrderFormToolStripMenuItem, Me.ListViewControlToolStripMenuItem})
        Me.PrelimsToolStripMenuItem.Name = "PrelimsToolStripMenuItem"
        Me.PrelimsToolStripMenuItem.Size = New System.Drawing.Size(113, 32)
        Me.PrelimsToolStripMenuItem.Text = "PRELIMS"
        '
        'RegistrationToolStripMenuItem
        '
        Me.RegistrationToolStripMenuItem.Name = "RegistrationToolStripMenuItem"
        Me.RegistrationToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.RegistrationToolStripMenuItem.Text = "Registration Form"
        '
        'BasicCalculatorToolStripMenuItem
        '
        Me.BasicCalculatorToolStripMenuItem.Name = "BasicCalculatorToolStripMenuItem"
        Me.BasicCalculatorToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.BasicCalculatorToolStripMenuItem.Text = "Basic Calculator"
        '
        'AgeEvaluatorToolStripMenuItem
        '
        Me.AgeEvaluatorToolStripMenuItem.Name = "AgeEvaluatorToolStripMenuItem"
        Me.AgeEvaluatorToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.AgeEvaluatorToolStripMenuItem.Text = "Age Evaluator"
        '
        'GradingCalculToolStripMenuItem
        '
        Me.GradingCalculToolStripMenuItem.Name = "GradingCalculToolStripMenuItem"
        Me.GradingCalculToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.GradingCalculToolStripMenuItem.Text = "Grading Calculator"
        '
        'OrderFormToolStripMenuItem
        '
        Me.OrderFormToolStripMenuItem.Name = "OrderFormToolStripMenuItem"
        Me.OrderFormToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.OrderFormToolStripMenuItem.Text = "Order Form"
        '
        'ListViewControlToolStripMenuItem
        '
        Me.ListViewControlToolStripMenuItem.Name = "ListViewControlToolStripMenuItem"
        Me.ListViewControlToolStripMenuItem.Size = New System.Drawing.Size(274, 32)
        Me.ListViewControlToolStripMenuItem.Text = "List View Control"
        '
        'MIDTERMSToolStripMenuItem
        '
        Me.MIDTERMSToolStripMenuItem.Name = "MIDTERMSToolStripMenuItem"
        Me.MIDTERMSToolStripMenuItem.Size = New System.Drawing.Size(138, 32)
        Me.MIDTERMSToolStripMenuItem.Text = "MIDTERMS"
        '
        'PREFINALSToolStripMenuItem
        '
        Me.PREFINALSToolStripMenuItem.Name = "PREFINALSToolStripMenuItem"
        Me.PREFINALSToolStripMenuItem.Size = New System.Drawing.Size(141, 32)
        Me.PREFINALSToolStripMenuItem.Text = "PRE FINALS"
        '
        'FINALSToolStripMenuItem
        '
        Me.FINALSToolStripMenuItem.Name = "FINALSToolStripMenuItem"
        Me.FINALSToolStripMenuItem.Size = New System.Drawing.Size(96, 32)
        Me.FINALSToolStripMenuItem.Text = "FINALS"
        '
        'EXITToolStripMenuItem
        '
        Me.EXITToolStripMenuItem.Name = "EXITToolStripMenuItem"
        Me.EXITToolStripMenuItem.Size = New System.Drawing.Size(68, 32)
        Me.EXITToolStripMenuItem.Text = "EXIT"
        '
        'stsmenu
        '
        Me.stsmenu.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.stsmenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.stsusername, Me.ToolStripStatusLabel2, Me.ststimer})
        Me.stsmenu.Location = New System.Drawing.Point(0, 742)
        Me.stsmenu.Name = "stsmenu"
        Me.stsmenu.Size = New System.Drawing.Size(1366, 26)
        Me.stsmenu.TabIndex = 145
        Me.stsmenu.Text = "StatusStrip1"
        '
        'stsusername
        '
        Me.stsusername.Name = "stsusername"
        Me.stsusername.Size = New System.Drawing.Size(450, 21)
        Me.stsusername.Spring = True
        Me.stsusername.Text = "-"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(450, 21)
        Me.ToolStripStatusLabel2.Spring = True
        Me.ToolStripStatusLabel2.Text = "Integrative Programming - 31E1"
        '
        'ststimer
        '
        Me.ststimer.Name = "ststimer"
        Me.ststimer.Size = New System.Drawing.Size(450, 21)
        Me.ststimer.Spring = True
        Me.ststimer.Text = "-"
        '
        'Datetime
        '
        Me.Datetime.Enabled = True
        Me.Datetime.Interval = 1000
        '
        'FormDisplayPanel
        '
        Me.FormDisplayPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FormDisplayPanel.Location = New System.Drawing.Point(0, 80)
        Me.FormDisplayPanel.Name = "FormDisplayPanel"
        Me.FormDisplayPanel.Size = New System.Drawing.Size(1366, 662)
        Me.FormDisplayPanel.TabIndex = 146
        '
        'frmmenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.FormDisplayPanel)
        Me.Controls.Add(Me.stsmenu)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmmenu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmmenu"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.stsmenu.ResumeLayout(False)
        Me.stsmenu.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents PrelimsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BasicCalculatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GradingCalculToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EXITToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MIDTERMSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PREFINALSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FINALSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AgeEvaluatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OrderFormToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListViewControlToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents stsmenu As StatusStrip
    Friend WithEvents stsusername As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents ststimer As ToolStripStatusLabel
    Friend WithEvents Datetime As Timer
    Friend WithEvents FormDisplayPanel As Panel
    Friend WithEvents Label11 As Label
End Class
