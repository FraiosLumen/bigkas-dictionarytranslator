<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.dgvWords = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtDefinition = New System.Windows.Forms.TextBox()
        Me.lbDefinition = New System.Windows.Forms.Label()
        Me.txtEnglish = New System.Windows.Forms.TextBox()
        Me.lbEnglish = New System.Windows.Forms.Label()
        Me.txtBisaya = New System.Windows.Forms.TextBox()
        Me.lbBIsaya = New System.Windows.Forms.Label()
        Me.txtTagalog = New System.Windows.Forms.TextBox()
        Me.lbTagalog = New System.Windows.Forms.Label()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.lblId = New System.Windows.Forms.Label()
        Me.btnId = New System.Windows.Forms.Label()
        CType(Me.dgvWords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(1032, 680)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(159, 50)
        Me.btnSave.TabIndex = 23
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(68, 680)
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(159, 50)
        Me.btnAdd.TabIndex = 21
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnLoad
        '
        Me.btnLoad.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Location = New System.Drawing.Point(160, 69)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(251, 57)
        Me.btnLoad.TabIndex = 20
        Me.btnLoad.Text = "Load"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'dgvWords
        '
        Me.dgvWords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvWords.Location = New System.Drawing.Point(579, 83)
        Me.dgvWords.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvWords.Name = "dgvWords"
        Me.dgvWords.RowHeadersWidth = 51
        Me.dgvWords.Size = New System.Drawing.Size(612, 590)
        Me.dgvWords.TabIndex = 19
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblId)
        Me.GroupBox1.Controls.Add(Me.btnId)
        Me.GroupBox1.Controls.Add(Me.txtDefinition)
        Me.GroupBox1.Controls.Add(Me.lbDefinition)
        Me.GroupBox1.Controls.Add(Me.txtEnglish)
        Me.GroupBox1.Controls.Add(Me.lbEnglish)
        Me.GroupBox1.Controls.Add(Me.txtBisaya)
        Me.GroupBox1.Controls.Add(Me.lbBIsaya)
        Me.GroupBox1.Controls.Add(Me.txtTagalog)
        Me.GroupBox1.Controls.Add(Me.lbTagalog)
        Me.GroupBox1.Location = New System.Drawing.Point(68, 133)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(452, 540)
        Me.GroupBox1.TabIndex = 24
        Me.GroupBox1.TabStop = False
        '
        'txtDefinition
        '
        Me.txtDefinition.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDefinition.Location = New System.Drawing.Point(55, 319)
        Me.txtDefinition.Multiline = True
        Me.txtDefinition.Name = "txtDefinition"
        Me.txtDefinition.Size = New System.Drawing.Size(350, 190)
        Me.txtDefinition.TabIndex = 33
        '
        'lbDefinition
        '
        Me.lbDefinition.AutoSize = True
        Me.lbDefinition.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDefinition.Location = New System.Drawing.Point(133, 279)
        Me.lbDefinition.Name = "lbDefinition"
        Me.lbDefinition.Size = New System.Drawing.Size(161, 25)
        Me.lbDefinition.TabIndex = 32
        Me.lbDefinition.Text = "English Definition"
        '
        'txtEnglish
        '
        Me.txtEnglish.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEnglish.Location = New System.Drawing.Point(236, 226)
        Me.txtEnglish.Name = "txtEnglish"
        Me.txtEnglish.Size = New System.Drawing.Size(169, 30)
        Me.txtEnglish.TabIndex = 31
        '
        'lbEnglish
        '
        Me.lbEnglish.AutoSize = True
        Me.lbEnglish.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEnglish.Location = New System.Drawing.Point(55, 229)
        Me.lbEnglish.Name = "lbEnglish"
        Me.lbEnglish.Size = New System.Drawing.Size(129, 25)
        Me.lbEnglish.TabIndex = 30
        Me.lbEnglish.Text = "English Word"
        '
        'txtBisaya
        '
        Me.txtBisaya.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBisaya.Location = New System.Drawing.Point(236, 174)
        Me.txtBisaya.Name = "txtBisaya"
        Me.txtBisaya.Size = New System.Drawing.Size(169, 30)
        Me.txtBisaya.TabIndex = 29
        '
        'lbBIsaya
        '
        Me.lbBIsaya.AutoSize = True
        Me.lbBIsaya.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbBIsaya.Location = New System.Drawing.Point(55, 179)
        Me.lbBIsaya.Name = "lbBIsaya"
        Me.lbBIsaya.Size = New System.Drawing.Size(124, 25)
        Me.lbBIsaya.TabIndex = 28
        Me.lbBIsaya.Text = "Bisaya Word"
        '
        'txtTagalog
        '
        Me.txtTagalog.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTagalog.Location = New System.Drawing.Point(236, 126)
        Me.txtTagalog.Name = "txtTagalog"
        Me.txtTagalog.Size = New System.Drawing.Size(169, 30)
        Me.txtTagalog.TabIndex = 27
        '
        'lbTagalog
        '
        Me.lbTagalog.AutoSize = True
        Me.lbTagalog.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTagalog.Location = New System.Drawing.Point(50, 126)
        Me.lbTagalog.Name = "lbTagalog"
        Me.lbTagalog.Size = New System.Drawing.Size(137, 25)
        Me.lbTagalog.TabIndex = 26
        Me.lbTagalog.Text = "Tagalog Word"
        '
        'btnUpdate
        '
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(361, 680)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(159, 50)
        Me.btnUpdate.TabIndex = 25
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'lblId
        '
        Me.lblId.AutoSize = True
        Me.lblId.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblId.Location = New System.Drawing.Point(231, 83)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(34, 25)
        Me.lblId.TabIndex = 35
        Me.lblId.Text = "00"
        '
        'btnId
        '
        Me.btnId.AutoSize = True
        Me.btnId.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnId.Location = New System.Drawing.Point(55, 83)
        Me.btnId.Name = "btnId"
        Me.btnId.Size = New System.Drawing.Size(31, 25)
        Me.btnId.TabIndex = 34
        Me.btnId.Text = "ID"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1216, 753)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnLoad)
        Me.Controls.Add(Me.dgvWords)
        Me.Name = "Form3"
        Me.Text = "Form3"
        CType(Me.dgvWords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnSave As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnLoad As Button
    Friend WithEvents dgvWords As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnUpdate As Button
    Friend WithEvents txtEnglish As TextBox
    Friend WithEvents lbEnglish As Label
    Friend WithEvents txtBisaya As TextBox
    Friend WithEvents lbBIsaya As Label
    Friend WithEvents txtTagalog As TextBox
    Friend WithEvents lbTagalog As Label
    Friend WithEvents txtDefinition As TextBox
    Friend WithEvents lbDefinition As Label
    Friend WithEvents lblId As Label
    Friend WithEvents btnId As Label
End Class
