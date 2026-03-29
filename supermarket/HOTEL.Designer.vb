<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.txtphone = New System.Windows.Forms.TextBox()
        Me.txtaddress = New System.Windows.Forms.TextBox()
        Me.txtdays = New System.Windows.Forms.TextBox()
        Me.cmbRoom = New System.Windows.Forms.ComboBox()
        Me.btnaddcustomer = New System.Windows.Forms.Button()
        Me.btnbook = New System.Windows.Forms.Button()
        Me.btncheckout = New System.Windows.Forms.Button()
        Me.btnrooms = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtname
        '
        Me.txtname.Location = New System.Drawing.Point(82, 58)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(100, 20)
        Me.txtname.TabIndex = 0
        '
        'txtphone
        '
        Me.txtphone.Location = New System.Drawing.Point(244, 58)
        Me.txtphone.Name = "txtphone"
        Me.txtphone.Size = New System.Drawing.Size(100, 20)
        Me.txtphone.TabIndex = 1
        '
        'txtaddress
        '
        Me.txtaddress.Location = New System.Drawing.Point(391, 58)
        Me.txtaddress.Name = "txtaddress"
        Me.txtaddress.Size = New System.Drawing.Size(100, 20)
        Me.txtaddress.TabIndex = 2
        '
        'txtdays
        '
        Me.txtdays.Location = New System.Drawing.Point(547, 58)
        Me.txtdays.Name = "txtdays"
        Me.txtdays.Size = New System.Drawing.Size(100, 20)
        Me.txtdays.TabIndex = 3
        '
        'cmbRoom
        '
        Me.cmbRoom.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cmbRoom.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbRoom.FormattingEnabled = True
        Me.cmbRoom.Location = New System.Drawing.Point(222, 152)
        Me.cmbRoom.Name = "cmbRoom"
        Me.cmbRoom.Size = New System.Drawing.Size(338, 37)
        Me.cmbRoom.TabIndex = 4
        Me.cmbRoom.Text = "TO SELECT ROOM"
        '
        'btnaddcustomer
        '
        Me.btnaddcustomer.Location = New System.Drawing.Point(169, 271)
        Me.btnaddcustomer.Name = "btnaddcustomer"
        Me.btnaddcustomer.Size = New System.Drawing.Size(107, 23)
        Me.btnaddcustomer.TabIndex = 5
        Me.btnaddcustomer.Text = "ADD CUSTOMER"
        Me.btnaddcustomer.UseVisualStyleBackColor = True
        '
        'btnbook
        '
        Me.btnbook.Location = New System.Drawing.Point(306, 270)
        Me.btnbook.Name = "btnbook"
        Me.btnbook.Size = New System.Drawing.Size(75, 23)
        Me.btnbook.TabIndex = 6
        Me.btnbook.Text = "BOOK"
        Me.btnbook.UseVisualStyleBackColor = True
        '
        'btncheckout
        '
        Me.btncheckout.Location = New System.Drawing.Point(416, 271)
        Me.btncheckout.Name = "btncheckout"
        Me.btncheckout.Size = New System.Drawing.Size(75, 23)
        Me.btncheckout.TabIndex = 7
        Me.btncheckout.Text = "CHECKOUT"
        Me.btncheckout.UseVisualStyleBackColor = True
        '
        'btnrooms
        '
        Me.btnrooms.Location = New System.Drawing.Point(527, 271)
        Me.btnrooms.Name = "btnrooms"
        Me.btnrooms.Size = New System.Drawing.Size(75, 23)
        Me.btnrooms.TabIndex = 8
        Me.btnrooms.Text = "ROOMS"
        Me.btnrooms.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.HotTrack
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnrooms)
        Me.Controls.Add(Me.btncheckout)
        Me.Controls.Add(Me.btnbook)
        Me.Controls.Add(Me.btnaddcustomer)
        Me.Controls.Add(Me.cmbRoom)
        Me.Controls.Add(Me.txtdays)
        Me.Controls.Add(Me.txtaddress)
        Me.Controls.Add(Me.txtphone)
        Me.Controls.Add(Me.txtname)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtname As TextBox
    Friend WithEvents txtphone As TextBox
    Friend WithEvents txtaddress As TextBox
    Friend WithEvents txtdays As TextBox
    Friend WithEvents cmbRoom As ComboBox
    Friend WithEvents btnaddcustomer As Button
    Friend WithEvents btnbook As Button
    Friend WithEvents btncheckout As Button
    Friend WithEvents btnrooms As Button
End Class
