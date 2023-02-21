<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.path = New System.Windows.Forms.TextBox()
        Me.pic = New System.Windows.Forms.PictureBox()
        Me.browse = New System.Windows.Forms.Button()
        Me.convert = New System.Windows.Forms.Button()
        Me.results2 = New System.Windows.Forms.TextBox()
        Me.results1 = New System.Windows.Forms.TextBox()
        Me.chkTab = New System.Windows.Forms.CheckBox()
        Me.Generate = New System.Windows.Forms.Button()
        Me.cd = New System.Windows.Forms.ColorDialog()
        Me.pbColor = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.pic, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbColor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ofd
        '
        Me.ofd.FileName = "OpenFileDialog1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Image Path:"
        '
        'path
        '
        Me.path.Location = New System.Drawing.Point(12, 32)
        Me.path.Name = "path"
        Me.path.ReadOnly = True
        Me.path.Size = New System.Drawing.Size(682, 27)
        Me.path.TabIndex = 1
        '
        'pic
        '
        Me.pic.Location = New System.Drawing.Point(12, 65)
        Me.pic.Name = "pic"
        Me.pic.Size = New System.Drawing.Size(58, 100)
        Me.pic.TabIndex = 2
        Me.pic.TabStop = False
        '
        'browse
        '
        Me.browse.Location = New System.Drawing.Point(600, 65)
        Me.browse.Name = "browse"
        Me.browse.Size = New System.Drawing.Size(94, 29)
        Me.browse.TabIndex = 3
        Me.browse.Text = "Browse"
        Me.browse.UseVisualStyleBackColor = True
        '
        'convert
        '
        Me.convert.Location = New System.Drawing.Point(600, 100)
        Me.convert.Name = "convert"
        Me.convert.Size = New System.Drawing.Size(94, 29)
        Me.convert.TabIndex = 4
        Me.convert.Text = "Convert"
        Me.convert.UseVisualStyleBackColor = True
        '
        'results2
        '
        Me.results2.Location = New System.Drawing.Point(349, 65)
        Me.results2.Multiline = True
        Me.results2.Name = "results2"
        Me.results2.Size = New System.Drawing.Size(228, 188)
        Me.results2.TabIndex = 5
        '
        'results1
        '
        Me.results1.Location = New System.Drawing.Point(94, 65)
        Me.results1.Multiline = True
        Me.results1.Name = "results1"
        Me.results1.Size = New System.Drawing.Size(228, 188)
        Me.results1.TabIndex = 6
        '
        'chkTab
        '
        Me.chkTab.AutoSize = True
        Me.chkTab.Location = New System.Drawing.Point(12, 171)
        Me.chkTab.Name = "chkTab"
        Me.chkTab.Size = New System.Drawing.Size(54, 24)
        Me.chkTab.TabIndex = 7
        Me.chkTab.Text = "Tab"
        Me.chkTab.UseVisualStyleBackColor = True
        '
        'Generate
        '
        Me.Generate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Generate.Location = New System.Drawing.Point(17, 84)
        Me.Generate.Name = "Generate"
        Me.Generate.Size = New System.Drawing.Size(79, 29)
        Me.Generate.TabIndex = 8
        Me.Generate.Text = "Generate"
        Me.Generate.UseVisualStyleBackColor = True
        '
        'pbColor
        '
        Me.pbColor.BackColor = System.Drawing.Color.Black
        Me.pbColor.Location = New System.Drawing.Point(64, 16)
        Me.pbColor.Name = "pbColor"
        Me.pbColor.Size = New System.Drawing.Size(32, 29)
        Me.pbColor.TabIndex = 9
        Me.pbColor.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 20)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Color:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.pbColor)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Generate)
        Me.GroupBox1.Location = New System.Drawing.Point(583, 135)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(110, 119)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(705, 266)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.chkTab)
        Me.Controls.Add(Me.results1)
        Me.Controls.Add(Me.results2)
        Me.Controls.Add(Me.convert)
        Me.Controls.Add(Me.browse)
        Me.Controls.Add(Me.pic)
        Me.Controls.Add(Me.path)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmMain"
        Me.Text = "Image2CSV"
        CType(Me.pic, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbColor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ofd As OpenFileDialog
    Friend WithEvents Label1 As Label
    Friend WithEvents path As TextBox
    Friend WithEvents pic As PictureBox
    Friend WithEvents browse As Button
    Friend WithEvents convert As Button
    Friend WithEvents results2 As TextBox
    Friend WithEvents results1 As TextBox
    Friend WithEvents chkTab As CheckBox
    Friend WithEvents Generate As Button
    Friend WithEvents cd As ColorDialog
    Friend WithEvents pbColor As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
End Class
