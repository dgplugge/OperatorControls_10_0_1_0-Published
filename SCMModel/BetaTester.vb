Public Class BetaTester

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mMachineName As String
    Public ReadOnly Property MachineName() As String
        Get
            Return mMachineName
        End Get
    End Property

    Private mUsernameList = Nothing
    Public ReadOnly Property UsernameList() As List(Of String)
        Get
            If mUsernameList Is Nothing Then
                mUsernameList = New List(Of String)
                mUsernameList.add("plugged")
                'mUsernameList.add("sharrows")
                'mUsernameList.add("ncieibflowlab")
            End If
            Return mUsernameList
        End Get
    End Property

    Private mMachinenameList = Nothing
    Public ReadOnly Property MachinenameList() As List(Of String)
        Get
            If mMachinenameList Is Nothing Then
                mMachinenameList = New List(Of String)
                mMachinenameList.add("NCIDT-P180-V")
            End If
            Return mMachinenameList
        End Get
    End Property

    Private mValidTester = False
    Public ReadOnly Property ValidTester() As Boolean
        Get
            Return mValidTester
        End Get
    End Property

    Private Sub Validate()

        If MachinenameList.Contains(MachineName) Then
            mValidTester = True
            Exit Sub
        End If

        If UsernameList.Contains(Username.ToLower) Then mValidTester = True

    End Sub

    Public Sub New()

        mUsername = System.Environment.UserName
        mMachineName = System.Environment.MachineName
        Validate()

    End Sub

End Class
