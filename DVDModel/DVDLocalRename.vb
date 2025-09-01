Public Class DVDLocalRename

    Public Property CurrentData As DVDLocalDataSet.DVDLocalDivaTableDataTable

    Private mDVDLocalDivaTableDataTable = Nothing
    Public ReadOnly Property DVDLocalDivaTableDataTable() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableDataTable Is Nothing Then mDVDLocalDivaTableDataTable = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableDataTable
        End Get
    End Property

    Private mDVDLocalScanTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalScanTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
        Get
            If mDVDLocalScanTableTableAdapter Is Nothing Then mDVDLocalScanTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
            Return mDVDLocalScanTableTableAdapter
        End Get
    End Property


    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private Sub RecursiveDelete(path As String)

        Dim parent = System.IO.Path.GetDirectoryName(path)
        If System.IO.Directory.GetDirectories(path).Count = 0 And System.IO.Directory.GetFiles(path).Count = 0 Then
            Try
                System.IO.Directory.Delete(path)
            Catch ex As Exception

            End Try
            RecursiveDelete(parent)
        End If

    End Sub

    Public Shared Event RenamingEvent(txt As String)
    Public Shared Event CheckUploadEvent(txt As String)
    Public Shared Event RenamingDoneEvent()
    Public Shared Event CheckUploadDoneEvent()

    Public Sub RenameExperiments()

        CurrentData = DVDLocalDivaTableDataTable.GetDataByDateOrder(Computer)
        For idx = 0 To CurrentData.Count - 1

            Dim sourcepath = CurrentData(idx).LocalDivaPath.Trim
            Dim targetpath = CurrentData(idx).DVDPath.Trim
            RaiseEvent RenamingEvent(sourcepath)

            If Not sourcepath = targetpath Then
                If HelperClasses.Utility.Create_Tree(targetpath) Then
                    For Each item In System.IO.Directory.GetFiles(sourcepath)
                        Try
                            Dim filename = System.IO.Path.GetFileName(item)
                            Dim targetspec = System.IO.Path.Combine(targetpath, filename)
                            System.IO.File.Move(item, targetspec)
                        Catch ex As Exception

                        End Try
                    Next
                End If
                RecursiveDelete(sourcepath)
                If Not CurrentData(idx).DVDFlag Then
                    DVDLocalScanTableTableAdapter.DeleteSingleRecordQuery(Computer, sourcepath)
                End If
                DVDLocalDivaTableDataTable.UpdateLocalToDVDTarget(Computer, sourcepath)
            End If

        Next
        RaiseEvent RenamingDoneEvent()

    End Sub

End Class
