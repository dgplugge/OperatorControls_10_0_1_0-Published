Public Class IsilonTransferProcessList

    Private mSourceDivaExperInfo As DivaExperModel.DivaExperInfo
    Public ReadOnly Property DivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mSourceDivaExperInfo
        End Get
    End Property

    Private mTargetDivaExperInfo As DivaExperModel.DivaExperInfo
    Public ReadOnly Property TargetDivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mTargetDivaExperInfo
        End Get
    End Property

    Private mSourcePathList As List(Of String)
    Public ReadOnly Property SourcePathList() As List(Of String)
        Get
            Return mSourcePathList
        End Get
    End Property
    Private Sub FillSourceInfoList()

        mSourceDivaExperInfoList = New List(Of DivaExperModel.DivaExperInfo)
        For Each item In SourcePathList
            Dim tmp = New DivaExperModel.DivaExperInfo(item)
            If tmp.Valid Then
                mSourceDivaExperInfoList.add(tmp)
            End If
        Next

    End Sub

    Private mSourceDivaExperInfoList = Nothing
    Public ReadOnly Property SourceDivaExperInfoList() As List(Of DivaExperModel.DivaExperInfo)
        Get
            If mSourceDivaExperInfoList Is Nothing Then FillSourceInfoList()
            Return mSourceDivaExperInfoList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mSourcePathList = lst

    End Sub

    Private ProcessThread As Threading.Thread
    Public Event ProcessFileEvent(path As String)
    Public Event ProcessPathEvent(path As String)
    Public Event ProcessDone(cnt As Integer)
    Public Event ProcessDoneSingle(cnt As Integer)
    Public Sub LaunchTransferProcess()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf TransferProcess))
        ProcessThread.Name = "Diva Transfer"
        ProcessThread.Start()

    End Sub

    Private mIsilonRoot As String = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot\Users"
    Public ReadOnly Property IsilonRoot() As String
        Get
            Return mIsilonRoot
        End Get
    End Property

    Private mIsilonTargetPath = Nothing
    Public ReadOnly Property IsilonTargetPath() As String
        Get
            If mIsilonTargetPath Is Nothing Then
                mIsilonTargetPath = System.IO.Path.Combine(IsilonRoot, DivaExperInfo.NciUser)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, "Diva Experiments")
                Dim uniquepath = String.Format("{0}_{1}_{2}_{3}_{4}", DivaExperInfo.SerialNumber, DivaExperInfo.DateNameFormat, DivaExperInfo.TimeNameFormat, DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, uniquepath)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, DivaExperInfo.User)
            End If
            Return mIsilonTargetPath
        End Get
    End Property

    Private mStartTime As DateTime
    Private mStopTime As DateTime
    Private mDuration As Integer
    Private Function IsilonCreateAndTranser() As Boolean

        mIsilonTargetPath = Nothing
        IsilonCreateAndTranser = False
        If HelperClasses.Utility.Create_Tree(IsilonTargetPath) Then
            mTranserLog.Add(String.Format("Path Created - {0}", IsilonTargetPath))
            For Each fil In System.IO.Directory.GetFiles(DivaExperInfo.LocalPath)
                Dim name = System.IO.Path.GetFileName(fil)
                Dim target = System.IO.Path.Combine(IsilonTargetPath, name)
                Try
                    System.IO.File.Copy(fil, target)
                Catch ex As Exception
                    mTranserLog.Add(ex.ToString)
                End Try
                RaiseEvent ProcessFileEvent(target)
                mTranserLog.Add(String.Format("Path Created - {0}", IsilonTargetPath))
                IsilonCreateAndTranser = True
            Next
        End If

    End Function

    Private Function IsilonValidation() As Boolean

        IsilonValidation = False
        Try
            mTranserLog.Add(String.Format("Validate ", IsilonTargetPath))
            mTargetDivaExperInfo = New DivaExperModel.DivaExperInfo(IsilonTargetPath)
            If mTargetDivaExperInfo.Checksum = mSourceDivaExperInfo.Checksum Then
                mTranserLog.Add(String.Format("Checksums match ", mTargetDivaExperInfo.Checksum))
                RaiseEvent ProcessPathEvent(String.Format("Checksums match ", mTargetDivaExperInfo.Checksum))
                IsilonValidation = True
            Else
                RaiseEvent ProcessPathEvent(String.Format("Checksum mismatch ", mTargetDivaExperInfo.Checksum))
                mTranserLog.Add(String.Format("Checksums mismatch "))
                mTranserLog.Add(String.Format("Source ", mSourceDivaExperInfo.Checksum))
                mTranserLog.Add(String.Format("Target ", mTargetDivaExperInfo.Checksum))
            End If
        Catch ex As Exception

        End Try

    End Function

    Private mIsilonTransferLog As DBTableClasses.IsilonTransferLog
    Public Property IsilonTransferLog() As DBTableClasses.IsilonTransferLog
        Get
            Return mIsilonTransferLog
        End Get
        Set(ByVal value As DBTableClasses.IsilonTransferLog)
            mIsilonTransferLog = value
        End Set
    End Property

    Private mIsilonTransferLogTableAdapter As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
    Public Property IsilonTransferLogTableAdapter() As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
        Get
            Return mIsilonTransferLogTableAdapter
        End Get
        Set(ByVal value As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter)
            mIsilonTransferLogTableAdapter = value
        End Set
    End Property

    Private Function IsilonLog() As Boolean

        IsilonLog = False
        Try
            IsilonTransferLog = New DBTableClasses.IsilonTransferLog(TargetDivaExperInfo.LocalPath, mStartTime, mStopTime, mDuration,
                                TargetDivaExperInfo.ExperDiskSpace, TargetDivaExperInfo.Checksum, TargetDivaExperInfo.SerialNumber,
                                TargetDivaExperInfo.NciUser, TargetDivaExperInfo.Rxxxxx, TargetDivaExperInfo.DivaDate)

            IsilonTransferLogTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter

            IsilonTransferLogTableAdapter.Insert(IsilonTransferLog.IsilonPath, IsilonTransferLog.TransferStart, IsilonTransferLog.TransferStop,
                                               IsilonTransferLog.TransferDuration, IsilonTransferLog.TransferSize, IsilonTransferLog.TransferChecksum, IsilonTransferLog.Machine,
                                               IsilonTransferLog.NciUser, IsilonTransferLog.Rxxxxx, IsilonTransferLog.ExperDate)
            IsilonLog = True
        Catch ex As Exception

        End Try

    End Function

    Private mSuccessfulTranser As Boolean
    Public ReadOnly Property SuccessfulTransfer() As Boolean
        Get
            Return mSuccessfulTranser
        End Get
    End Property

    Private mTranserLog As New List(Of String)
    Public ReadOnly Property TranserLog() As List(Of String)
        Get
            Return mTranserLog
        End Get
    End Property

    Private Sub TransferProcess()

        mSuccessfulTranser = False
        For Each item In SourceDivaExperInfoList
            mStartTime = Now
            mSourceDivaExperInfo = item
            RaiseEvent ProcessPathEvent(item.LocalPath)
            If IsilonCreateAndTranser() Then
                If IsilonValidation() Then
                    mStopTime = Now
                    mDuration = Math.Round((mStopTime - mStartTime).TotalSeconds, 2)
                    If IsilonLog() Then
                        mSuccessfulTranser = True
                    End If
                End If
            End If
            RaiseEvent ProcessDoneSingle(System.IO.Directory.GetFiles(item.LocalPath).Count)
        Next
        RaiseEvent ProcessDone(SourceDivaExperInfoList.Count)

    End Sub

End Class
