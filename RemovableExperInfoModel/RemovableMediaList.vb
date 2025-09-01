Imports System.IO

Public Class RemovableMediaList

    Private mMediaIdentList = Nothing
    Public ReadOnly Property MediaIdentList() As List(Of String)
        Get
            If mMediaIdentList Is Nothing Then
                mMediaIdentList = (From row In RemovableConfigTableAdapter.GetData Select row.RemovableIdent).Distinct.ToList
            End If
            Return mMediaIdentList
        End Get
    End Property

    Private mPathList = Nothing
    Public ReadOnly Property PathList() As List(Of String)
        Get
            If mPathList Is Nothing Then
                mPathList = (From row In RemovableConfigTableAdapter.GetData Select row.LoadPath.Trim).Distinct.ToList
            End If
            Return mPathList
        End Get
    End Property

    Private Sub ScanDrives()

        mRemovableDriveList = New List(Of RemovablePathInfo)
        For Each item In PathList
            Try
                mRemovableDriveList.add(New RemovablePathInfo(item))
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mRemovableDriveList = Nothing
    Public ReadOnly Property RemovableDriveList() As List(Of RemovablePathInfo)
        Get
            If mRemovableDriveList Is Nothing Then ScanDrives()
            Return mRemovableDriveList
        End Get
    End Property


    Private mAvailablePathList = Nothing
    Public ReadOnly Property AvailablePathList() As List(Of String)
        Get
            If mAvailablePathList Is Nothing Then
                ScanDrives()
            End If
            Return mAvailablePathList
        End Get
    End Property



    Private mRemovableConfigTableAdapter = Nothing
    Public ReadOnly Property RemovableConfigTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
        Get
            If mRemovableConfigTableAdapter Is Nothing Then mRemovableConfigTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
            Return mRemovableConfigTableAdapter
        End Get
    End Property



End Class
