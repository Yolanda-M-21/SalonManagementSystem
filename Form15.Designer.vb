<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmClientDashboard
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
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.grpBookAppointment = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnBookAppointment = New System.Windows.Forms.Button()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboEmployee = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboService = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dgvPayments = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dgvServices = New System.Windows.Forms.DataGridView()
        Me.GlamHubDataSet = New God_sGraceSalon.GlamHubDataSet()
        Me.GlamHubDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GlamHubDataSetBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnManageAppointments = New System.Windows.Forms.Button()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.cboTimeSlot = New System.Windows.Forms.ComboBox()
        Me.lblTimeSlotStatus = New System.Windows.Forms.Label()
        Me.grpBookAppointment.SuspendLayout()
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvServices, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GlamHubDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GlamHubDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GlamHubDataSetBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Rockwell", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(20, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(114, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Available Services"
        '
        'grpBookAppointment
        '
        Me.grpBookAppointment.Controls.Add(Me.lblTimeSlotStatus)
        Me.grpBookAppointment.Controls.Add(Me.cboTimeSlot)
        Me.grpBookAppointment.Controls.Add(Me.Label6)
        Me.grpBookAppointment.Controls.Add(Me.btnBookAppointment)
        Me.grpBookAppointment.Controls.Add(Me.dtpDate)
        Me.grpBookAppointment.Controls.Add(Me.Label4)
        Me.grpBookAppointment.Controls.Add(Me.cboEmployee)
        Me.grpBookAppointment.Controls.Add(Me.Label3)
        Me.grpBookAppointment.Controls.Add(Me.cboService)
        Me.grpBookAppointment.Controls.Add(Me.Label2)
        Me.grpBookAppointment.Font = New System.Drawing.Font("Rockwell", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBookAppointment.Location = New System.Drawing.Point(23, 332)
        Me.grpBookAppointment.Name = "grpBookAppointment"
        Me.grpBookAppointment.Size = New System.Drawing.Size(503, 204)
        Me.grpBookAppointment.TabIndex = 3
        Me.grpBookAppointment.TabStop = False
        Me.grpBookAppointment.Text = "BOOK APPOINTMENT"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(10, 138)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(59, 14)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "TimeSlot:"
        '
        'btnBookAppointment
        '
        Me.btnBookAppointment.Location = New System.Drawing.Point(320, 105)
        Me.btnBookAppointment.Name = "btnBookAppointment"
        Me.btnBookAppointment.Size = New System.Drawing.Size(151, 23)
        Me.btnBookAppointment.TabIndex = 9
        Me.btnBookAppointment.Text = "Book Appointment"
        Me.btnBookAppointment.UseVisualStyleBackColor = True
        '
        'dtpDate
        '
        Me.dtpDate.Location = New System.Drawing.Point(100, 105)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpDate.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 110)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(36, 14)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Date:"
        '
        'cboEmployee
        '
        Me.cboEmployee.FormattingEnabled = True
        Me.cboEmployee.Location = New System.Drawing.Point(100, 65)
        Me.cboEmployee.Name = "cboEmployee"
        Me.cboEmployee.Size = New System.Drawing.Size(200, 22)
        Me.cboEmployee.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 14)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Employee:"
        '
        'cboService
        '
        Me.cboService.FormattingEnabled = True
        Me.cboService.Location = New System.Drawing.Point(100, 25)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(200, 22)
        Me.cboService.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 14)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Service:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Rockwell", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(600, 20)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(102, 16)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Payment History"
        '
        'dgvPayments
        '
        Me.dgvPayments.BackgroundColor = System.Drawing.Color.White
        Me.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPayments.Location = New System.Drawing.Point(495, 50)
        Me.dgvPayments.Name = "dgvPayments"
        Me.dgvPayments.ReadOnly = True
        Me.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPayments.Size = New System.Drawing.Size(476, 241)
        Me.dgvPayments.TabIndex = 5
        '
        'btnRefresh
        '
        Me.btnRefresh.Font = New System.Drawing.Font("Rockwell", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(589, 417)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(120, 40)
        Me.btnRefresh.TabIndex = 6
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'dgvServices
        '
        Me.dgvServices.BackgroundColor = System.Drawing.Color.White
        Me.dgvServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvServices.Location = New System.Drawing.Point(12, 50)
        Me.dgvServices.Name = "dgvServices"
        Me.dgvServices.ReadOnly = True
        Me.dgvServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvServices.Size = New System.Drawing.Size(447, 200)
        Me.dgvServices.TabIndex = 7
        '
        'GlamHubDataSet
        '
        Me.GlamHubDataSet.DataSetName = "GlamHubDataSet"
        Me.GlamHubDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GlamHubDataSetBindingSource
        '
        Me.GlamHubDataSetBindingSource.DataSource = Me.GlamHubDataSet
        Me.GlamHubDataSetBindingSource.Position = 0
        '
        'GlamHubDataSetBindingSource1
        '
        Me.GlamHubDataSetBindingSource1.DataSource = Me.GlamHubDataSet
        Me.GlamHubDataSetBindingSource1.Position = 0
        '
        'btnManageAppointments
        '
        Me.btnManageAppointments.Font = New System.Drawing.Font("Rockwell", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnManageAppointments.Location = New System.Drawing.Point(744, 397)
        Me.btnManageAppointments.Name = "btnManageAppointments"
        Me.btnManageAppointments.Size = New System.Drawing.Size(104, 43)
        Me.btnManageAppointments.TabIndex = 8
        Me.btnManageAppointments.Text = "View all Appointments"
        Me.btnManageAppointments.UseVisualStyleBackColor = True
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Font = New System.Drawing.Font("Rockwell", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel1.LinkColor = System.Drawing.Color.Black
        Me.LinkLabel1.Location = New System.Drawing.Point(13, 4)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(37, 13)
        Me.LinkLabel1.TabIndex = 10
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Home"
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.DisabledLinkColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LinkLabel2.Font = New System.Drawing.Font("Rockwell", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel2.LinkColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LinkLabel2.Location = New System.Drawing.Point(927, 4)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(48, 14)
        Me.LinkLabel2.TabIndex = 11
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Log out"
        '
        'cboTimeSlot
        '
        Me.cboTimeSlot.FormattingEnabled = True
        Me.cboTimeSlot.Location = New System.Drawing.Point(100, 138)
        Me.cboTimeSlot.Name = "cboTimeSlot"
        Me.cboTimeSlot.Size = New System.Drawing.Size(200, 22)
        Me.cboTimeSlot.TabIndex = 12
        '
        'lblTimeSlotStatus
        '
        Me.lblTimeSlotStatus.AutoSize = True
        Me.lblTimeSlotStatus.Location = New System.Drawing.Point(100, 167)
        Me.lblTimeSlotStatus.Name = "lblTimeSlotStatus"
        Me.lblTimeSlotStatus.Size = New System.Drawing.Size(23, 14)
        Me.lblTimeSlotStatus.TabIndex = 13
        Me.lblTimeSlotStatus.Text = "...."
        '
        'frmClientDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1037, 561)
        Me.Controls.Add(Me.LinkLabel2)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.btnManageAppointments)
        Me.Controls.Add(Me.dgvServices)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.dgvPayments)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.grpBookAppointment)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmClientDashboard"
        Me.Text = "Client's Dashboard"
        Me.grpBookAppointment.ResumeLayout(False)
        Me.grpBookAppointment.PerformLayout()
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvServices, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GlamHubDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GlamHubDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GlamHubDataSetBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents grpBookAppointment As GroupBox
    Friend WithEvents btnBookAppointment As Button
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents cboEmployee As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cboService As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dgvPayments As DataGridView
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvServices As DataGridView
    Friend WithEvents GlamHubDataSetBindingSource1 As BindingSource
    Friend WithEvents GlamHubDataSet As GlamHubDataSet
    Friend WithEvents GlamHubDataSetBindingSource As BindingSource
    Friend WithEvents btnManageAppointments As Button
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents LinkLabel2 As LinkLabel
    Friend WithEvents Label6 As Label
    Friend WithEvents lblTimeSlotStatus As Label
    Friend WithEvents cboTimeSlot As ComboBox
End Class
