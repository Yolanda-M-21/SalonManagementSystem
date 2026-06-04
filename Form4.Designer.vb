<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminHome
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
        Me.statusStrip = New System.Windows.Forms.StatusStrip()
        Me.toolUserInfo = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolDateTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlMainContent = New System.Windows.Forms.Panel()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnInventory = New System.Windows.Forms.Button()
        Me.btnServices = New System.Windows.Forms.Button()
        Me.btnPayments = New System.Windows.Forms.Button()
        Me.btnAppointments = New System.Windows.Forms.Button()
        Me.btnEmployees = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.linkCancel = New System.Windows.Forms.LinkLabel()
        Me.statusStrip.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'statusStrip
        '
        Me.statusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolUserInfo, Me.toolDateTime})
        Me.statusStrip.Location = New System.Drawing.Point(180, 572)
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New System.Drawing.Size(844, 22)
        Me.statusStrip.TabIndex = 7
        Me.statusStrip.Text = "StatusStrip1"
        '
        'toolUserInfo
        '
        Me.toolUserInfo.Name = "toolUserInfo"
        Me.toolUserInfo.Size = New System.Drawing.Size(116, 17)
        Me.toolUserInfo.Text = "Logged in as: Admin"
        '
        'toolDateTime
        '
        Me.toolDateTime.Name = "toolDateTime"
        Me.toolDateTime.Size = New System.Drawing.Size(39, 17)
        Me.toolDateTime.Text = "Ready"
        '
        'pnlMainContent
        '
        Me.pnlMainContent.BackColor = System.Drawing.Color.White
        Me.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMainContent.Location = New System.Drawing.Point(180, 18)
        Me.pnlMainContent.Name = "pnlMainContent"
        Me.pnlMainContent.Size = New System.Drawing.Size(844, 576)
        Me.pnlMainContent.TabIndex = 6
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.pnlSidebar.Controls.Add(Me.btnInventory)
        Me.pnlSidebar.Controls.Add(Me.btnServices)
        Me.pnlSidebar.Controls.Add(Me.btnPayments)
        Me.pnlSidebar.Controls.Add(Me.btnAppointments)
        Me.pnlSidebar.Controls.Add(Me.btnEmployees)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 18)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(180, 576)
        Me.pnlSidebar.TabIndex = 5
        '
        'btnInventory
        '
        Me.btnInventory.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventory.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInventory.Location = New System.Drawing.Point(27, 264)
        Me.btnInventory.Name = "btnInventory"
        Me.btnInventory.Size = New System.Drawing.Size(111, 40)
        Me.btnInventory.TabIndex = 6
        Me.btnInventory.Text = "Inventory Management"
        Me.btnInventory.UseVisualStyleBackColor = False
        '
        'btnServices
        '
        Me.btnServices.BackColor = System.Drawing.SystemColors.Window
        Me.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnServices.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnServices.Location = New System.Drawing.Point(27, 201)
        Me.btnServices.Name = "btnServices"
        Me.btnServices.Size = New System.Drawing.Size(111, 40)
        Me.btnServices.TabIndex = 5
        Me.btnServices.Text = "Services Management"
        Me.btnServices.UseVisualStyleBackColor = False
        '
        'btnPayments
        '
        Me.btnPayments.BackColor = System.Drawing.SystemColors.Window
        Me.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPayments.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPayments.Location = New System.Drawing.Point(27, 141)
        Me.btnPayments.Name = "btnPayments"
        Me.btnPayments.Size = New System.Drawing.Size(111, 40)
        Me.btnPayments.TabIndex = 4
        Me.btnPayments.Text = "Payment Processing"
        Me.btnPayments.UseVisualStyleBackColor = False
        '
        'btnAppointments
        '
        Me.btnAppointments.BackColor = System.Drawing.SystemColors.Window
        Me.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAppointments.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAppointments.Location = New System.Drawing.Point(27, 81)
        Me.btnAppointments.Name = "btnAppointments"
        Me.btnAppointments.Size = New System.Drawing.Size(111, 40)
        Me.btnAppointments.TabIndex = 3
        Me.btnAppointments.Text = "Appointment Bookings"
        Me.btnAppointments.UseVisualStyleBackColor = False
        '
        'btnEmployees
        '
        Me.btnEmployees.BackColor = System.Drawing.SystemColors.Window
        Me.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEmployees.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEmployees.Location = New System.Drawing.Point(27, 18)
        Me.btnEmployees.Name = "btnEmployees"
        Me.btnEmployees.Size = New System.Drawing.Size(111, 40)
        Me.btnEmployees.TabIndex = 2
        Me.btnEmployees.Text = "Employee Management"
        Me.btnEmployees.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Lucida Fax", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(163, 18)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "WELCOME, ADMIN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.AliceBlue
        Me.Panel1.Controls.Add(Me.linkCancel)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(180, 18)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(844, 50)
        Me.Panel1.TabIndex = 8
        '
        'linkCancel
        '
        Me.linkCancel.AutoSize = True
        Me.linkCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.linkCancel.Location = New System.Drawing.Point(552, 18)
        Me.linkCancel.Name = "linkCancel"
        Me.linkCancel.Size = New System.Drawing.Size(45, 15)
        Me.linkCancel.TabIndex = 0
        Me.linkCancel.TabStop = True
        Me.linkCancel.Text = "Logout"
        '
        'frmAdminHome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1024, 594)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.statusStrip)
        Me.Controls.Add(Me.pnlMainContent)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmAdminHome"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "YOUR DASHBOARD"
        Me.statusStrip.ResumeLayout(False)
        Me.statusStrip.PerformLayout()
        Me.pnlSidebar.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents statusStrip As StatusStrip
    Friend WithEvents toolUserInfo As ToolStripStatusLabel
    Friend WithEvents toolDateTime As ToolStripStatusLabel
    Friend WithEvents pnlMainContent As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnServices As Button
    Friend WithEvents btnPayments As Button
    Friend WithEvents btnAppointments As Button
    Friend WithEvents btnEmployees As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents linkCancel As LinkLabel
End Class
