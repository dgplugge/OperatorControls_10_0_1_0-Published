Partial Class DataSetFlowControl
    Partial Public Class FcsRunRootInfoDataTable

        Public Overridable Overloads Function FcsRunRootPathList(ByVal dataTable As DataSetFlowControl.FcsRunRootInfoDataTable) As List(Of String)

            FcsRunRootPathList = New List(Of String)
            FcsRunRootPathList.AddRange(From x In dataTable.ToList Select x.FcsRunRootPath)

        End Function

    End Class
End Class

Namespace FcsRunTransferModel.DataSetFlowControlTableAdapters

    Partial Public Class FcsRunRootInfoTableAdapter
    End Class


End Namespace
