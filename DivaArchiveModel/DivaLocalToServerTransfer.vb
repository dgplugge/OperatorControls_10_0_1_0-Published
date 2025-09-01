Public Class DivaLocalToServerTransfer

    Private mTransExper As DivaLibrary.DivaExper
    Public Property TransExper() As DivaLibrary.DivaExper
        Get
            Return mTransExper
        End Get
        Set(ByVal value As DivaLibrary.DivaExper)
            mTransExper = value
        End Set
    End Property

    Private mValidFCSFileList As ArrayList
    Public ReadOnly Property ValidFcsFileList As ArrayList
        Get
            Return mValidFCSFileList
        End Get
    End Property

    Private Sub LogOriginalSize()

        mValidFCSFileList = New ArrayList
        If System.IO.Directory.Exists(TransExper.LocalPath) Then
            Dim info As IO.FileInfo
            Dim fcsfile As FCS_Classes.FCS_File
            For Each File In System.IO.Directory.GetFiles(TransExper.LocalPath)
                info = New IO.FileInfo(File)
                DivaLibrary.DivaLogger.Log_Info(String.Format("{0} - Size {1}", info.FullName, info.Length))
                If info.Extension.ToLower.Contains("fcs") Then
                    fcsfile = New FCS_Classes.FCS_File(File)
                    If fcsfile.ValidData Then
                        mValidFCSFileList.Add(info.FullName)
                    Else
                        DivaLibrary.DivaLogger.Log_Info(String.Format("Invalid FCS file: {0}", info.FullName))
                    End If
                End If
            Next
        End If

    End Sub

    Private mArchiveLog As New ArrayList
    Public ReadOnly Property ArchiveLog() As ArrayList
        Get
            Return mArchiveLog
        End Get
    End Property

    Private Sub LogProgress(txt As String)

        mArchiveLog.Add(txt)

    End Sub

    ' dgp rev 4/29/2011 Archive the current experiment
    Public Function ArchiveExper() As Boolean

        ArchiveExper = False
        LogOriginalSize()
        LogProgress("Log Original Done")
        If TransExper.TransferExper() Then
            LogProgress("Transfer Successful")
            TransExper.RecordExper()
            LogProgress("Record Successful")
            ArchiveExper = True
            If TransExper.BackupExper() Then
                TransExper.RecordExper()
                ArchiveExper = True
            End If
        Else
            LogProgress("Transfer failed")
            LogProgress(TransExper.ArchiveStatus)
        End If

    End Function

    Public Sub New(exper As DivaLibrary.DivaExper)

        mTransExper = exper
        LogProgress(String.Format("Experiment to Archive {0}", exper.LocalPath))

    End Sub

End Class
