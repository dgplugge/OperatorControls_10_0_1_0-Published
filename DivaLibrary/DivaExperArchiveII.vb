Imports System.Threading

' Name:     Diva Experiment Archive
' Author:   Donald G Plugge
' Date:     2/20/2013
' Purpose:  Diva Experiment Archiving and Restoring
' 
Public Class DivaExperArchiveII

    Public Delegate Sub RestoreDoneEventHandler(ok As Boolean)
    Public Shared Event RestoreDoneEvent As RestoreDoneEventHandler
    Public Delegate Sub RestoreTransferEventHandler(idx As Integer, file As String)
    Public Shared Event RestoreTransferEvent As RestoreTransferEventHandler

    Private Shared mRestoreTargetRoot = Nothing
    Public Shared Property RestoreTargetRoot As String
        Get
            Return mRestoreTargetRoot
        End Get
        Set(value As String)
            mRestoreTargetRoot = value
        End Set
    End Property

    Private Shared mSourcePath
    Public Shared ReadOnly Property SourcePath As String
        Get
            Return mSourcePath
        End Get
    End Property

    Public Shared Function DivaExperimentToRestore(path) As Boolean

        mSourcePath = path
        CurArchive = New DivaExperII(path)
        Return CurArchive.Valid_Exper

    End Function

    Private Shared mTargetPath = Nothing
    Public Shared ReadOnly Property TargetPath As String
        Get
            If CurArchive.ValidDivaXML Then EstablishTarget()
            Return mTargetPath
        End Get
    End Property

    Public Shared Sub EstablishTarget()

        Dim xml = System.IO.Path.GetFileNameWithoutExtension(CurArchive.DivaXMLFile)
        Dim dat = Format(CurArchive.NormalExperDate, "yyyyMMdd")
        mTargetPath = System.IO.Path.Combine(RestoreTargetRoot, CurArchive.SerialNumber)
        mTargetPath = System.IO.Path.Combine(mTargetPath, CurArchive.Year)
        mTargetPath = System.IO.Path.Combine(mTargetPath, dat)
        mTargetPath = System.IO.Path.Combine(mTargetPath, xml)

    End Sub

    Private Shared Sub RestoreThread()

        Dim FileCnt = System.IO.Directory.GetFiles(SourcePath).Count
        Dim SuccessCnt = 0
        Try
            If CurArchive.ValidDivaXML Then
                If System.IO.Directory.Exists(TargetPath) Then
                    MsgBox("Experiment already exists", MsgBoxStyle.Information)
                Else
                    Dim name
                    Dim targetspec
                    If HelperClasses.Utility.Create_Tree(TargetPath) Then
                        For Each fil In System.IO.Directory.GetFiles(SourcePath)
                            Try
                                name = System.IO.Path.GetFileName(fil)
                                targetspec = System.IO.Path.Combine(TargetPath, name)
                                System.IO.File.Copy(fil, targetspec, True)
                                SuccessCnt += 1
                                RaiseEvent RestoreTransferEvent(SuccessCnt, fil)
                            Catch ex As Exception

                            End Try
                        Next
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        RaiseEvent RestoreDoneEvent(FileCnt = SuccessCnt)

    End Sub

    Public Shared Sub LaunchRestore()

        Dim objThread As New Thread(New ThreadStart(AddressOf RestoreThread))
        objThread.Name = "Diva Restore"
        objThread.Start()

    End Sub

    Private Shared mCurElement As XElement
    Public Shared Property CurElement As XElement
        Get
            Return mCurElement
        End Get
        Set(value As XElement)
            mCurElement = value
        End Set
    End Property

    Private Shared mRestorePath = Nothing
    Public Shared Property RestorePath As String
        Get
            If mRestorePath Is Nothing Then mRestorePath = RetrieveValue("AbsoluteLocal")
            Return mRestorePath
        End Get
        Set(value As String)
            mRestorePath = value
        End Set
    End Property

    Private Shared mCurList = Nothing
    Public Shared ReadOnly Property CurList
        Get
            If mCurList Is Nothing Then mCurList = (From item In CurElement.Descendants() Select item).ToList
            Return mCurList
        End Get
    End Property

    Private Shared mCurArchive As DivaExperII
    Public Shared Property CurArchive As DivaExperII
        Get
            Return mCurArchive
        End Get
        Set(value As DivaExperII)
            mCurArchive = value
        End Set
    End Property

    Public Shared Function RetrieveValue(name) As String
        For Each CurItem In CurList
            If name.ToString.ToLower = CurItem.Name.LocalName.ToLower() Then
                Return CurItem.value
            End If
        Next
        Return ""
    End Function

End Class
