<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCodeSearch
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
        Me.GroupBox12 = New System.Windows.Forms.GroupBox()
        Me.lstSearchResults = New System.Windows.Forms.ListBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lstSourceCode = New System.Windows.Forms.ListBox()
        Me.GroupBox11 = New System.Windows.Forms.GroupBox()
        Me.togRegExFlag = New System.Windows.Forms.CheckBox()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.cmdSearch = New System.Windows.Forms.Button()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.txtSearchExpress = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cmdCompare = New System.Windows.Forms.Button()
        Me.txtCompare2 = New System.Windows.Forms.TextBox()
        Me.txtCompare1 = New System.Windows.Forms.TextBox()
        Me.txtSnippet = New System.Windows.Forms.TextBox()
        Me.numBuffer = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox12.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox11.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.numBuffer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox12
        '
        Me.GroupBox12.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox12.Controls.Add(Me.lstSearchResults)
        Me.GroupBox12.Location = New System.Drawing.Point(6, 330)
        Me.GroupBox12.Name = "GroupBox12"
        Me.GroupBox12.Size = New System.Drawing.Size(790, 204)
        Me.GroupBox12.TabIndex = 10
        Me.GroupBox12.TabStop = False
        Me.GroupBox12.Text = "Search Results"
        '
        'lstSearchResults
        '
        Me.lstSearchResults.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstSearchResults.FormattingEnabled = True
        Me.lstSearchResults.Location = New System.Drawing.Point(6, 19)
        Me.lstSearchResults.Name = "lstSearchResults"
        Me.lstSearchResults.Size = New System.Drawing.Size(778, 173)
        Me.lstSearchResults.TabIndex = 7
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.lstSourceCode)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(790, 204)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Source Code"
        '
        'lstSourceCode
        '
        Me.lstSourceCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstSourceCode.FormattingEnabled = True
        Me.lstSourceCode.Location = New System.Drawing.Point(6, 19)
        Me.lstSourceCode.Name = "lstSourceCode"
        Me.lstSourceCode.Size = New System.Drawing.Size(778, 173)
        Me.lstSourceCode.TabIndex = 7
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.numBuffer)
        Me.GroupBox11.Controls.Add(Me.txtSnippet)
        Me.GroupBox11.Controls.Add(Me.togRegExFlag)
        Me.GroupBox11.Controls.Add(Me.cmdClear)
        Me.GroupBox11.Controls.Add(Me.cmdSearch)
        Me.GroupBox11.Controls.Add(Me.GroupBox8)
        Me.GroupBox11.Location = New System.Drawing.Point(6, 222)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(790, 104)
        Me.GroupBox11.TabIndex = 12
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "File Search"
        '
        'togRegExFlag
        '
        Me.togRegExFlag.AutoSize = True
        Me.togRegExFlag.Location = New System.Drawing.Point(87, 25)
        Me.togRegExFlag.Name = "togRegExFlag"
        Me.togRegExFlag.Size = New System.Drawing.Size(81, 17)
        Me.togRegExFlag.TabIndex = 7
        Me.togRegExFlag.Text = "Reg Expres"
        Me.togRegExFlag.UseVisualStyleBackColor = True
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(288, 19)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(75, 23)
        Me.cmdClear.TabIndex = 6
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'cmdSearch
        '
        Me.cmdSearch.Location = New System.Drawing.Point(6, 19)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.Size = New System.Drawing.Size(75, 23)
        Me.cmdSearch.TabIndex = 5
        Me.cmdSearch.Text = "Search"
        Me.cmdSearch.UseVisualStyleBackColor = True
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.txtSearchExpress)
        Me.GroupBox8.Location = New System.Drawing.Point(6, 48)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(357, 45)
        Me.GroupBox8.TabIndex = 5
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Search Expression"
        '
        'txtSearchExpress
        '
        Me.txtSearchExpress.Location = New System.Drawing.Point(6, 19)
        Me.txtSearchExpress.Name = "txtSearchExpress"
        Me.txtSearchExpress.Size = New System.Drawing.Size(344, 20)
        Me.txtSearchExpress.TabIndex = 2
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 644)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 13
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.Controls.Add(Me.cmdCompare)
        Me.GroupBox4.Controls.Add(Me.txtCompare2)
        Me.GroupBox4.Controls.Add(Me.txtCompare1)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 540)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(790, 98)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Compare"
        '
        'cmdCompare
        '
        Me.cmdCompare.Location = New System.Drawing.Point(7, 72)
        Me.cmdCompare.Name = "cmdCompare"
        Me.cmdCompare.Size = New System.Drawing.Size(75, 23)
        Me.cmdCompare.TabIndex = 5
        Me.cmdCompare.Text = "Compare"
        Me.cmdCompare.UseVisualStyleBackColor = True
        '
        'txtCompare2
        '
        Me.txtCompare2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCompare2.Location = New System.Drawing.Point(6, 45)
        Me.txtCompare2.Name = "txtCompare2"
        Me.txtCompare2.Size = New System.Drawing.Size(778, 20)
        Me.txtCompare2.TabIndex = 4
        '
        'txtCompare1
        '
        Me.txtCompare1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCompare1.Location = New System.Drawing.Point(6, 19)
        Me.txtCompare1.Name = "txtCompare1"
        Me.txtCompare1.Size = New System.Drawing.Size(778, 20)
        Me.txtCompare1.TabIndex = 3
        '
        'txtSnippet
        '
        Me.txtSnippet.Location = New System.Drawing.Point(369, 19)
        Me.txtSnippet.Multiline = True
        Me.txtSnippet.Name = "txtSnippet"
        Me.txtSnippet.Size = New System.Drawing.Size(413, 74)
        Me.txtSnippet.TabIndex = 8
        '
        'numBuffer
        '
        Me.numBuffer.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.numBuffer.Location = New System.Drawing.Point(174, 22)
        Me.numBuffer.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.numBuffer.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.numBuffer.Name = "numBuffer"
        Me.numBuffer.Size = New System.Drawing.Size(108, 20)
        Me.numBuffer.TabIndex = 9
        Me.numBuffer.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'frmCodeSearch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Turquoise
        Me.ClientSize = New System.Drawing.Size(800, 679)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox11)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox12)
        Me.Name = "frmCodeSearch"
        Me.Text = "Code Search"
        Me.GroupBox12.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.numBuffer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox12 As GroupBox
    Friend WithEvents lstSearchResults As ListBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstSourceCode As ListBox
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents cmdClear As Button
    Friend WithEvents cmdSearch As Button
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents txtSearchExpress As TextBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents cmdCompare As Button
    Friend WithEvents txtCompare2 As TextBox
    Friend WithEvents txtCompare1 As TextBox
    Friend WithEvents togRegExFlag As CheckBox
    Friend WithEvents numBuffer As NumericUpDown
    Friend WithEvents txtSnippet As TextBox
End Class
