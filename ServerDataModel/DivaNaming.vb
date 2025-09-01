Public Class DivaNaming

    Private mFullPath As String
    Public ReadOnly Property FullPath() As String
        Get
            Return mFullPath
        End Get
    End Property

    Private mExperMachine = Nothing
    Public ReadOnly Property ExperMachine() As String
        Get
            If mExperMachine Is Nothing Then ParseName()
            Return mExperMachine
        End Get
    End Property

    Private mExperYear = Nothing
    Public ReadOnly Property ExperYear() As String
        Get
            If mExperYear Is Nothing Then ParseName()
            Return mExperYear
        End Get
    End Property

    Private mExperYYYYMMDD = Nothing
    Public ReadOnly Property ExperYYYYMMDD() As String
        Get
            If mExperYYYYMMDD Is Nothing Then ParseName()
            Return mExperYYYYMMDD
        End Get
    End Property

    Private mExperUser = Nothing
    Public ReadOnly Property ExperUser() As String
        Get
            If mExperUser Is Nothing Then ParseName()
            Return mExperUser
        End Get
    End Property

    Private mExperRun = Nothing
    Public ReadOnly Property ExperRun() As String
        Get
            If mExperRun Is Nothing Then ParseName()
            Return mExperRun
        End Get
    End Property

    Private mExperSubPath = Nothing
    Public ReadOnly Property ExperSubPath() As String
        Get
            If mExperSubPath Is Nothing Then ParseName()
            Return mExperSubPath
        End Get
    End Property

    Public Sub New(path As String)

        mFullPath = path

    End Sub

    Private Sub ParseName()

        Dim name = System.IO.Path.GetFileNameWithoutExtension(FullPath)
        Dim arr() = name.Split("_")
        If arr.Length > 4 Then
            mExperMachine = arr(0)
            mExperYear = CDate(arr(1)).ToString("yyyy")
            mExperYYYYMMDD = CDate(arr(1)).ToString("yyyyMMdd")
            mExperUser = arr(3)
            mExperRun = arr(4)
            mExperSubPath = String.Format("{0}\{1}\{2}\{3}\{4}", ExperMachine, ExperYear, ExperYYYYMMDD, ExperUser, ExperRun)
        End If

    End Sub

End Class
