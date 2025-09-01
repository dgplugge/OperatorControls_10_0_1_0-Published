Public Class DivaLocalInfo

    Private mArchivedList As List(Of String) = New List(Of String)
    Public ReadOnly Property ArchivedList() As List(Of String)
        Get
            Return mArchivedList
        End Get
    End Property

    Private mUnArchivedList As List(Of String) = New List(Of String)
    Public ReadOnly Property UnArchivedList() As List(Of String)
        Get
            Return mUnArchivedList
        End Get
    End Property

    Private mFullScanList As List(Of String)
    Public Property FullScanList() As List(Of String)
        Get
            Return mFullScanList
        End Get
        Set(ByVal value As List(Of String))
            mFullScanList = value
        End Set
    End Property

    Private mDivaUploadStatus As DivaUploadStatus

    Public Sub New()

    End Sub

    Public Property DivaUploadStatus() As DivaUploadStatus
        Get
            Return mDivaUploadStatus
        End Get
        Set(ByVal value As DivaUploadStatus)
            mDivaUploadStatus = value
        End Set
    End Property

    Private mErrorFlag As Boolean = False
    Public Property ErrorFlag() As Boolean
        Get
            Return mErrorFlag
        End Get
        Set(ByVal value As Boolean)
            mErrorFlag = value
        End Set
    End Property

    Private mErrorMessage As String
    Public Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
        Set(ByVal value As String)
            mErrorMessage = value
        End Set
    End Property

    Public Sub ProcessDivaList()

        ErrorFlag = False
        Try
            For Each item In FullScanList
                If Not ArchivedList.Contains(item) Then
                    If Not UnArchivedList.Contains(item) Then UnArchivedList.Add(item)
                End If
            Next

        Catch ex As Exception
            ErrorFlag = True
            ErrorMessage = String.Format("{0} processing FullScanList", ex.Message)
        End Try

        Try
            Dim tmp = New List(Of String)
            For Each item In UnArchivedList
                Try
                    DivaUploadStatus = New DivaUploadStatus(item)
                    If DivaUploadStatus.ServerLocationList.Count = 0 Then
                        tmp.Add(item)
                    Else
                        ArchivedList.Add(item)
                    End If
                Catch ex As Exception
                    ErrorFlag = True
                    ErrorMessage = String.Format("{0} {1}", item, ex.Message)
                End Try
            Next

            mUnArchivedList = New List(Of String)
            For Each item In tmp
                mUnArchivedList.Add(item)
            Next

        Catch ex As Exception
            ErrorFlag = True
            ErrorMessage = String.Format("{0} processing UnArchived", ex.Message)
        End Try

    End Sub

End Class
