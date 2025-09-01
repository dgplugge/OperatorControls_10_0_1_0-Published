Public Class RunTrackerReservedActualRunPairing

    Private mRunInfo As RunTrackerModel.DateTrackerInfo
    Public Property RunInfo() As RunTrackerModel.DateTrackerInfo
        Get
            Return mRunInfo
        End Get
        Set(ByVal value As RunTrackerModel.DateTrackerInfo)
            mRunInfo = value
        End Set
    End Property

    Private mReserveInfo As RunTrackerModel.DateTrackerInfo
    Public Property ReserveInfo() As RunTrackerModel.DateTrackerInfo
        Get
            Return mReserveInfo
        End Get
        Set(ByVal value As RunTrackerModel.DateTrackerInfo)
            mReserveInfo = value
        End Set
    End Property

    Private mValidMatchFlag As Boolean = False
    Public ReadOnly Property ValidMatchFlag() As Boolean
        Get
            Return mValidMatchFlag
        End Get
    End Property

    Private mDeleteReservedPath As Boolean = False
    Public ReadOnly Property DeleteReservedPath() As Boolean
        Get
            Return mDeleteReservedPath
        End Get
    End Property

    Public Sub New(run As RunTrackerModel.DateTrackerInfo, res As RunTrackerModel.DateTrackerInfo)

        mRunInfo = run
        mReserveInfo = res
        If run Is Nothing Or res Is Nothing Then Exit Sub
        Try
            If Not System.IO.Directory.GetFiles(run.FullSpec).Count = 0 Then
                mValidMatchFlag = True
                If System.IO.Directory.Exists(res.FullSpec) Then mDeleteReservedPath = True
            End If
        Catch ex As Exception
            mValidMatchFlag = False
        End Try

    End Sub

End Class
