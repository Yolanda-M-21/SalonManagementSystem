<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmpDashboard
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
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolUserInfo = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolDateTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlMainContent = New System.Windows.Forms.Panel()
        Me.pnlSideBar = New System.Windows.Forms.Panel()
        Me.btnServices = New System.Windows.Forms.Button()
        Me.btnAppointments = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.StatusStrip1.SuspendLayout()
        Me.pnlSideBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolUserInfo, Me.toolDateTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 539)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(800, 22)
        Me.StatusStrip1.TabIndex = 7
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'toolUserInfo
        '
        Me.toolUserInfo.Name = "toolUserInfo"
        Me.toolUserInfo.Size = New System.Drawing.Size(129, 17)
        Me.toolUserInfo.Text = "Logged in as Employee"
        '
        'toolDateTime
        '
        Me.toolDateTime.Name = "toolDateTime"
        Me.toolDateTime.Size = New System.Drawing.Size(74, 17)
        Me.toolDateTime.Text = "Current Date"
        '
        'pnlMainContent
        '
        Me.pnlMainContent.Font = New System.Drawing.Font("Rockwell", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlMainContent.Location = New System.Drawing.Point(284, 66)
        Me.pnlMainContent.Name = "pnlMainContent"
        Me.pnlMainContent.Size = New System.Drawing.Size(471, 273)
        Me.pnlMainContent.TabIndex = 6
        '
        'pnlSideBar
        '
        Me.pnlSideBar.Controls.Add(Me.btnServices)
        Me.pnlSideBar.Controls.Add(Me.btnAppointments)
        Me.pnlSideBar.Font = New System.Drawing.Font("Rockwell", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlSideBar.Location = New System.Drawing.Point(12, 66)
        Me.pnlSideBar.Name = "pnlSideBar"
        Me.pnlSideBar.Size = New System.Drawing.Size(179, 257)
        Me.pnlSideBar.TabIndex = 5
        '
        'btnServices
        '
        Me.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnServices.Location = New System.Drawing.Point(14, 110)
        Me.btnServices.Name = "btnServices"
        Me.btnServices.Size = New System.Drawing.Size(150, 43)
        Me.btnServices.TabIndex = 1
        Me.btnServices.Text = "My services"
        Me.btnServices.UseVisualStyleBackColor = True
        '
        'btnAppointments
        '
        Me.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAppointments.Location = New System.Drawing.Point(14, 39)
        Me.btnAppointments.Name = "btnAppointments"
        Me.btnAppointments.Size = New System.Drawing.Size(150, 43)
        Me.btnAppointments.TabIndex = 0
        Me.btnAppointments.Text = "My Appointments"
        Me.btnAppointments.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Rockwell", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(18, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(173, 19)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Welcome, Employee"
        '
        'frmEmpDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 561)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.pnlMainContent)
        Me.Controls.Add(Me.pnlSideBar)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmEmpDashboard"
        Me.Text = "DASHBOARD"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.pnlSideBar.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolUserInfo As ToolStripStatusLabel
    Friend WithEvents toolDateTime As ToolStripStatusLabel
    Friend WithEvents pnlMainContent As Panel
    Friend WithEvents pnlSideBar As Panel
    Friend WithEvents btnServices As Button
    Friend WithEvents btnAppointments As Button
    Friend WithEvents Label1 As Label
End Class
