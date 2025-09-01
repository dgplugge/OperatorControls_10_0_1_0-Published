<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTestControl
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
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.FcsRunRootInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ComboBox1
        '
        Me.ComboBox1.DataSource = Me.FcsRunRootInfoBindingSource
        Me.ComboBox1.DisplayMember = "FcsRunRootPath"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(23, 32)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(638, 21)
        Me.ComboBox1.TabIndex = 0
        Me.ComboBox1.ValueMember = "FcsRunRootInfoId"
        '
        'FcsRunRootInfoBindingSource
        '
        Me.FcsRunRootInfoBindingSource.DataMember = "FcsRunRootInfo"
        '
        'frmTestControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ComboBox1)
        Me.Name = "frmTestControl"
        Me.Text = "frmTestControl"
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ComboBox1 As Windows.Forms.ComboBox
    '    Friend WithEvents DataSetFlowControl As DataSetFlowControl
    Friend WithEvents FcsRunRootInfoBindingSource As Windows.Forms.BindingSource
    '   Friend WithEvents FcsRunRootInfoTableAdapter As DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
End Class
