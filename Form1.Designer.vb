<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBookAppointment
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
        Me.btnClear = New System.Windows.Forms.Button()
        Me.cbotimeSlot = New System.Windows.Forms.ComboBox()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.cboService = New System.Windows.Forms.ComboBox()
        Me.timeSlot = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Service = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Email = New System.Windows.Forms.Label()
        Me.txtPNum = New System.Windows.Forms.TextBox()
        Me.PNum = New System.Windows.Forms.Label()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.FName = New System.Windows.Forms.Label()
        Me.btnBook = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblServiceDetails = New System.Windows.Forms.Label()
        Me.lblTimeSlotStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(182, 408)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 29
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'cbotimeSlot
        '
        Me.cbotimeSlot.FormattingEnabled = True
        Me.cbotimeSlot.Location = New System.Drawing.Point(338, 355)
        Me.cbotimeSlot.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbotimeSlot.Name = "cbotimeSlot"
        Me.cbotimeSlot.Size = New System.Drawing.Size(121, 21)
        Me.cbotimeSlot.TabIndex = 28
        '
        'dtpDate
        '
        Me.dtpDate.Location = New System.Drawing.Point(338, 300)
        Me.dtpDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(199, 20)
        Me.dtpDate.TabIndex = 27
        '
        'cboService
        '
        Me.cboService.FormattingEnabled = True
        Me.cboService.Location = New System.Drawing.Point(338, 254)
        Me.cboService.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(121, 21)
        Me.cboService.TabIndex = 26
        '
        'timeSlot
        '
        Me.timeSlot.AutoSize = True
        Me.timeSlot.Location = New System.Drawing.Point(179, 355)
        Me.timeSlot.Name = "timeSlot"
        Me.timeSlot.Size = New System.Drawing.Size(130, 13)
        Me.timeSlot.TabIndex = 25
        Me.timeSlot.Text = "PREFERRED TIMESLOT"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(179, 304)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(36, 13)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "DATE"
        '
        'Service
        '
        Me.Service.AutoSize = True
        Me.Service.Location = New System.Drawing.Point(179, 257)
        Me.Service.Name = "Service"
        Me.Service.Size = New System.Drawing.Size(101, 13)
        Me.Service.TabIndex = 23
        Me.Service.Text = "CHOOSE SERVICE"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(338, 196)
        Me.txtEmail.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(121, 20)
        Me.txtEmail.TabIndex = 22
        '
        'Email
        '
        Me.Email.AutoSize = True
        Me.Email.Location = New System.Drawing.Point(179, 199)
        Me.Email.Name = "Email"
        Me.Email.Size = New System.Drawing.Size(39, 13)
        Me.Email.TabIndex = 21
        Me.Email.Text = "EMAIL"
        '
        'txtPNum
        '
        Me.txtPNum.Location = New System.Drawing.Point(338, 159)
        Me.txtPNum.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPNum.Name = "txtPNum"
        Me.txtPNum.Size = New System.Drawing.Size(121, 20)
        Me.txtPNum.TabIndex = 20
        '
        'PNum
        '
        Me.PNum.AutoSize = True
        Me.PNum.Location = New System.Drawing.Point(179, 162)
        Me.PNum.Name = "PNum"
        Me.PNum.Size = New System.Drawing.Size(95, 13)
        Me.PNum.TabIndex = 18
        Me.PNum.Text = "PHONE NUMBER"
        '
        'txtFName
        '
        Me.txtFName.Location = New System.Drawing.Point(338, 103)
        Me.txtFName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(121, 20)
        Me.txtFName.TabIndex = 17
        '
        'FName
        '
        Me.FName.AutoSize = True
        Me.FName.Location = New System.Drawing.Point(179, 106)
        Me.FName.Name = "FName"
        Me.FName.Size = New System.Drawing.Size(67, 13)
        Me.FName.TabIndex = 16
        Me.FName.Text = "FULLNAME:"
        '
        'btnBook
        '
        Me.btnBook.Font = New System.Drawing.Font("Microsoft Tai Le", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBook.Location = New System.Drawing.Point(539, 408)
        Me.btnBook.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnBook.Name = "btnBook"
        Me.btnBook.Size = New System.Drawing.Size(93, 30)
        Me.btnBook.TabIndex = 15
        Me.btnBook.Text = "BOOK NOW"
        Me.btnBook.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(392, 455)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(39, 13)
        Me.lblStatus.TabIndex = 30
        Me.lblStatus.Text = "Label1"
        '
        'lblServiceDetails
        '
        Me.lblServiceDetails.AutoSize = True
        Me.lblServiceDetails.Location = New System.Drawing.Point(580, 254)
        Me.lblServiceDetails.Name = "lblServiceDetails"
        Me.lblServiceDetails.Size = New System.Drawing.Size(39, 13)
        Me.lblServiceDetails.TabIndex = 31
        Me.lblServiceDetails.Text = "Label1"
        '
        'lblTimeSlotStatus
        '
        Me.lblTimeSlotStatus.AutoSize = True
        Me.lblTimeSlotStatus.Location = New System.Drawing.Point(580, 358)
        Me.lblTimeSlotStatus.Name = "lblTimeSlotStatus"
        Me.lblTimeSlotStatus.Size = New System.Drawing.Size(19, 13)
        Me.lblTimeSlotStatus.TabIndex = 32
        Me.lblTimeSlotStatus.Text = "...."
        '
        'frmBookAppointment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1002, 570)
        Me.Controls.Add(Me.lblTimeSlotStatus)
        Me.Controls.Add(Me.lblServiceDetails)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.cbotimeSlot)
        Me.Controls.Add(Me.dtpDate)
        Me.Controls.Add(Me.cboService)
        Me.Controls.Add(Me.timeSlot)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Service)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Email)
        Me.Controls.Add(Me.txtPNum)
        Me.Controls.Add(Me.PNum)
        Me.Controls.Add(Me.txtFName)
        Me.Controls.Add(Me.FName)
        Me.Controls.Add(Me.btnBook)
        Me.Name = "frmBookAppointment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnClear As Button
    Friend WithEvents cbotimeSlot As ComboBox
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents cboService As ComboBox
    Friend WithEvents timeSlot As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Service As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Email As Label
    Friend WithEvents txtPNum As TextBox
    Friend WithEvents PNum As Label
    Friend WithEvents txtFName As TextBox
    Friend WithEvents FName As Label
    Friend WithEvents btnBook As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblServiceDetails As Label
    Friend WithEvents lblTimeSlotStatus As Label
End Class
