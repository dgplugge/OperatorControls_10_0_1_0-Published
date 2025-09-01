Public Class FlowDataGating

    Private mDataRoot As String
    Public Property DataRoot() As String
        Get
            Return mDataRoot
        End Get
        Set(ByVal value As String)
            mDataRoot = value
        End Set
    End Property

    Private mRunName As String
    Public Property RunName() As String
        Get
            Return mRunname
        End Get
        Set(ByVal value As String)
            mRunname = value
        End Set
    End Property

    Private mFileName As String
    Public Property FileName() As String
        Get
            Return mFileName
        End Get
        Set(ByVal value As String)
            mFileName = value
        End Set
    End Property

    Private mFileNameList As ArrayList
    Public Property FileNameList() As ArrayList
        Get
            Return mFileNameList
        End Get
        Set(ByVal value As ArrayList)
            mFileNameList = value
        End Set
    End Property

    Public Sub New(path As String)

        If System.IO.Directory.Exists(path) Then
            RunName = System.IO.Path.GetFileNameWithoutExtension(path)
            DataRoot = System.IO.Path.GetDirectoryName(path)
        ElseIf System.IO.File.Exists(path) Then
            FileName = System.IO.Path.GetFileName(path)
            Dim parent = System.IO.Path.GetDirectoryName(path)
            RunName = System.IO.Path.GetFileNameWithoutExtension(parent)
            DataRoot = System.IO.Path.GetDirectoryName(parent)
        End If

    End Sub



    Sub AddGate(p1 As Integer, Lo As Double, Hi As Double)



    End Sub

    Sub SaveGate(p1 As String)



    End Sub

End Class
