Public Class DivaUserInfo

    Private mUserAssignedFlag As Boolean = False
    Public ReadOnly Property UserAssignedFlag() As Boolean
        Get
            Return mUserAssignedFlag
        End Get
    End Property

    Private mValidDivaFlag As Boolean = False
    Public ReadOnly Property ValidDivaFlag() As Boolean
        Get
            Return mValidDivaFlag
        End Get
    End Property

    Private mNciUserName As String = ""
    Public ReadOnly Property NciUserName() As String
        Get
            Return mNciUserName
        End Get
    End Property

    Private mDivaPath As String
    Public ReadOnly Property DivaPath() As String
        Get
            Return mDivaPath
        End Get
    End Property

    Private mDivaXmlApi As DivaXmlApi
    Public ReadOnly Property DivaXmlApi() As DivaXmlApi
        Get
            Return mDivaXmlApi
        End Get
    End Property
    Public Sub New(path As String)

        mDivaPath = path
        Try
            mDivaXmlApi = New DivaXmlApi(path)
            If mDivaXmlApi.ValidDivaXml Then
                mValidDivaFlag = True
                If mDivaXmlApi.AssignedNCIFlag Then
                    mUserAssignedFlag = True
                    mNciUserName = mDivaXmlApi.NciUser
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

End Class
