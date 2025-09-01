Partial Class FCSRunsSamplesDataSet
End Class

Namespace FCSRunsSamplesDataSetTableAdapters

    Partial Public Class FullDivaTableTableAdapter
    End Class
End Namespace

Namespace FCSRunsSamplesDataSetTableAdapters
    Partial Public Class FullDivaTableTableAdapter

        Private mdgpDivaRestoreExperInfo As DivaRestoreExperInfo
        Public Property dgpDivaRestorExperInfo() As DivaRestoreExperInfo
            Get
                Return mdgpDivaRestoreExperInfo
            End Get
            Set(ByVal value As DivaRestoreExperInfo)
                mdgpDivaRestoreExperInfo = value
            End Set
        End Property

    End Class

End Namespace

Namespace DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters

    Partial Public Class FullDivaTableTableAdapter
    End Class
End Namespace
