Public Class IsilonArchive

    Private mCurrentExper As DivaExper
    Public ReadOnly Property CurrentExper() As DivaExper
        Get
            Return mCurrentExper
        End Get
    End Property

    Public Sub New(exper As DivaExper)

        mCurrentExper = exper

    End Sub

    Public Event TransferEvent(path As String, sz As Integer)
    Public Event TransferDoneEvent(cnt As Integer)

    Private mDivaScanThread As Threading.Thread
    Public ReadOnly Property DivaScanThread As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
    End Property

    Private mTargetPath = Nothing
    Public ReadOnly Property TargetPath() As String
        Get
            If mTargetPath Is Nothing Then
                mTargetPath = System.IO.Path.Combine(IsilonConfig.ExperimentServerRoot, "Users")
                mTargetPath = System.IO.Path.Combine(mTargetPath, CurrentExper.AssignedNCIUser)
                mTargetPath = System.IO.Path.Combine(mTargetPath, "Diva Experiments")
                mTargetPath = System.IO.Path.Combine(mTargetPath, CurrentExper.NewUniquePath)
                mTargetPath = System.IO.Path.Combine(mTargetPath, CurrentExper.User)
            End If
            Return mTargetPath
        End Get
    End Property

    Private mFailedTransfers As List(Of String)
    Public ReadOnly Property FailedTransfer() As List(Of String)
        Get
            Return mFailedTransfers
        End Get
    End Property

    Private mSuccessfulTransfers As List(Of String)
    Public ReadOnly Property SuccessfulTransfers() As List(Of String)
        Get
            Return mSuccessfulTransfers
        End Get
    End Property

    Private Sub TransferThread()

        mFailedTransfers = New List(Of String)
        mSuccessfulTransfers = New List(Of String)
        If System.IO.Directory.Exists(CurrentExper.LocalPath) Then
            If Not System.IO.Directory.Exists(TargetPath) Then
                If HelperClasses.Utility.Create_Tree(TargetPath) Then
                    For Each fil In System.IO.Directory.GetFiles(CurrentExper.LocalPath)
                        Dim Filename = System.IO.Path.GetFileName(fil)
                        Dim NewFile = System.IO.Path.Combine(TargetPath, Filename)
                        Try
                            System.IO.File.Copy(fil, NewFile)
                            mSuccessfulTransfers.Add(NewFile)
                            Dim sz = New IO.FileInfo(NewFile).Length / 1024 / 1024
                            RaiseEvent TransferEvent(String.Format("Successful {0}", Filename), Math.Round(sz, 0))
                        Catch ex As Exception
                            mFailedTransfers.Add(NewFile)
                            RaiseEvent TransferEvent(String.Format("Failed {0}", Filename), 0)
                        End Try
                    Next
                End If
            End If
        End If
        If FailedTransfer.Count = 0 Then

        End If

    End Sub

    Public Sub LaunchTransfer()

        mDivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf TransferThread))
        mDivaScanThread.Name = "Diva Scanner"
        mDivaScanThread.Start()

    End Sub

End Class
