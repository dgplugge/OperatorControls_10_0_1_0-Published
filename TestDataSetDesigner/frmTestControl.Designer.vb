<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTestControl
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
        Me.lstUploadPaths = New System.Windows.Forms.ComboBox()
        Me.FcsRunRootInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetFlowControl = New FcsRunTransferModel.DataSetFlowControl()
        Me.FcsRunRootInfoTableAdapter = New FcsRunTransferModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter()
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetFlowControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lstUploadPaths
        '
        Me.lstUploadPaths.DataSource = Me.FcsRunRootInfoBindingSource
        Me.lstUploadPaths.FormattingEnabled = True
        Me.lstUploadPaths.Location = New System.Drawing.Point(50, 41)
        Me.lstUploadPaths.Name = "lstUploadPaths"
        Me.lstUploadPaths.Size = New System.Drawing.Size(582, 21)
        Me.lstUploadPaths.TabIndex = 0
        Me.lstUploadPaths.Text = "System.Data.DataViewManagerListItemTypeDescriptor"
        Me.lstUploadPaths.ValueMember = "FcsRunRootInfoId"
        '
        'FcsRunRootInfoBindingSource
        '
        Me.FcsRunRootInfoBindingSource.DataMember = "FcsRunRootInfo"
        Me.FcsRunRootInfoBindingSource.DataSource = Me.DataSetFlowControl
        '
        'DataSetFlowControl
        '
        Me.DataSetFlowControl.DataSetName = "DataSetFlowControl"
        Me.DataSetFlowControl.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FcsRunRootInfoTableAdapter
        '
        Me.FcsRunRootInfoTableAdapter.ClearBeforeFill = True
        '
        'frmTestControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstUploadPaths)
        Me.Name = "frmTestControl"
        Me.Text = "Form1"
        CType(Me.FcsRunRootInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetFlowControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstUploadPaths As ComboBox
    Friend WithEvents DataSetFlowControl As FcsRunTransferModel.DataSetFlowControl
    Friend WithEvents FcsRunRootInfoBindingSource As BindingSource
    Friend WithEvents FcsRunRootInfoTableAdapter As FcsRunTransferModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
End Class
