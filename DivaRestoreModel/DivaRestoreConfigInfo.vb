<System.Serializable()>
Public Class DivaRestoreConfigInfo
    Public Sub New()
    End Sub

    Public Sub New(ByVal Keyword As String, ByVal arr As List(Of String))
        mKeyword = Keyword
        mValueList = arr
    End Sub

    Private mKeyword As String
    Public Property Keyword() As String
        Get
            Return mKeyword
        End Get
        Set(ByVal value As String)
            mKeyword = value
        End Set
    End Property

    Private mValueList As List(Of String)
    Public Property ValueList As List(Of String)
        Get
            Return mValueList
        End Get
        Set(value As List(Of String))
            mValueList = value
        End Set
    End Property

End Class

