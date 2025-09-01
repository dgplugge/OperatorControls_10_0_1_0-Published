Public Class DivaRestorePathNaming

    Private mOriginalPath As String
    Public ReadOnly Property OriginalPath() As String
        Get
            Return mOriginalPath
        End Get
    End Property

    Private Sub ParseName()

        mNameArray = New List(Of String)
        Dim tmp = OriginalPath.Split("\")
        For idx = 4 To 0 Step -1
            mNameArray.add(tmp(tmp.Count - 1 - idx))
        Next

    End Sub

    Private mNameArray = Nothing
    Public ReadOnly Property NameArray As List(Of String)
        Get
            If mNameArray Is Nothing Then ParseName()
            Return mNameArray
        End Get
    End Property

    Private mDivaExperInfo As DivaExperModel.DivaExperInfo
    Public ReadOnly Property DivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
    End Property

    Private mTargetPath = Nothing
    Public ReadOnly Property TargetPath() As String
        Get
            mTargetPath = LocalRoot
            If StateHash(ExperState.ExperMachine) Then mTargetPath = System.IO.Path.Combine(mTargetPath, DivaExperInfo.SerialNumber)
            If StateHash(ExperState.ExperYear) Then mTargetPath = System.IO.Path.Combine(mTargetPath, DivaExperInfo.Year)
            If StateHash(ExperState.ExperDate) Then mTargetPath = System.IO.Path.Combine(mTargetPath, DivaExperInfo.DateYYYYMMDD)
            If StateHash(ExperState.ExperUser) Then mTargetPath = System.IO.Path.Combine(mTargetPath, DivaExperInfo.NciUser)
            If StateHash(ExperState.ExperRun) Then mTargetPath = System.IO.Path.Combine(mTargetPath, DivaExperInfo.Rxxxxx)
            mTargetPath = System.IO.Path.Combine(mTargetPath, ExperName)
            Return mTargetPath
        End Get
    End Property

    Private mExperName = Nothing
    Public ReadOnly Property ExperName As String
        Get
            Return mExperName
        End Get
    End Property

    Public Sub New(path As String)

        mOriginalPath = path
        mDivaExperInfo = New DivaExperModel.DivaExperInfo(path)
        For Each item In System.IO.Directory.GetFiles(path, "*.xml")
            mExperName = System.IO.Path.GetFileNameWithoutExtension(item)
            Exit For
        Next

    End Sub

    Private mLocalRoot As String
    Public Property LocalRoot() As String
        Get
            Return mLocalRoot
        End Get
        Set(ByVal value As String)
            mLocalRoot = value
        End Set
    End Property

    Private Sub CreateHash()

        mstateHash = New Hashtable
        mstateHash.add(ExperState.All, False)
        mstateHash.add(ExperState.ExperMachine, False)
        mstateHash.add(ExperState.ExperYear, True)
        mstateHash.add(ExperState.ExperDate, True)
        mstateHash.add(ExperState.ExperUser, False)
        mstateHash.add(ExperState.ExperRun, False)

    End Sub

    Private mstateHash = Nothing
    Public ReadOnly Property StateHash() As Hashtable
        Get
            If mstateHash Is Nothing Then CreateHash()
            Return mstateHash
        End Get
    End Property

    Private Sub InitToggleList()

        mInitToggle = New List(Of Boolean)
        mInitToggle.add(StateHash((ExperState.ExperMachine)))
        mInitToggle.add(StateHash((ExperState.ExperYear)))
        mInitToggle.add(StateHash((ExperState.ExperDate)))
        mInitToggle.add(StateHash((ExperState.ExperUser)))
        mInitToggle.add(StateHash((ExperState.ExperRun)))

    End Sub

    Private mInitToggle = Nothing
    Public ReadOnly Property InitToggle() As List(Of Boolean)
        Get
            If mInitToggle Is Nothing Then InitToggleList()
            Return mInitToggle
        End Get
    End Property

    Public Enum ExperState
        All = 0
        ExperMachine = 1
        ExperYear = 2
        ExperDate = 3
        ExperUser = 4
        ExperRun = 5
    End Enum

End Class
