Public Class UNCDivaInfo

    Private mUNCPath As String = ""
    Public ReadOnly Property UNCPath() As String
        Get
            Return mUNCPath
        End Get
    End Property


    Private mServer As String = ""
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Public Sub New(path As String)

        mUNCPath = path.Trim
        Dim arr = mUNCPath.Split("\")
        If arr.Length > 3 Then mServer = arr(2)

    End Sub

    Public Overrides Function Equals(ByVal obj As Object) As Boolean
        If Not (TypeOf obj Is UNCDivaInfo) Then Return False
        Dim p = CType(obj, UNCDivaInfo)
        Return p.UNCPath = UNCPath
    End Function


End Class
