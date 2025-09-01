Imports System.Xml
Imports System.IO

Public Class ServerShareXMLStore

    Private mServerShareInfoList As List(Of ServerShareInfo)
    Public Property ServerShareInfoList As List(Of ServerShareInfo)
        Get
            Return mServerShareInfoList
        End Get
        Set(value As List(Of ServerShareInfo))
            mServerShareInfoList = value
        End Set
    End Property

    Private mValidReadFlag As Boolean = False
    Public Property ValidReadFlag() As Boolean
        Get
            Return mValidReadFlag
        End Get
        Set(ByVal value As Boolean)
            mValidReadFlag = value
        End Set
    End Property

    ' dgp rev 2020/1/15 deserialize
    Public Sub Deserialize()

        Try
            ServerShareInfoList = New List(Of ServerShareInfo)

            Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(List(Of ServerShareInfo)))

            Dim fs As New FileStream(CurrentConfigSpec, FileMode.Open, FileAccess.Read)

            ServerShareInfoList = XmlWriter.Deserialize(fs)

            fs.Close()

            ValidReadFlag = True

        Catch ex As Exception
            ValidReadFlag = False
        End Try

    End Sub

    ' dgp rev 2020/1/15 test path to config
    Private mCurrentConfigSpec As String
    Public Property CurrentConfigSpec As String
        Get
            Return mCurrentConfigSpec
        End Get
        Set(value As String)
            mCurrentConfigSpec = value
        End Set
    End Property

    Public Sub New(spec As String)

        mCurrentConfigSpec = spec

    End Sub

    Private mCurrentServerShareInfo As ServerShareInfo
    Public Property CurrentServerShareInfo() As ServerShareInfo
        Get
            Return mCurrentServerShareInfo
        End Get
        Set(ByVal value As ServerShareInfo)
            mCurrentServerShareInfo = value
        End Set
    End Property

    ' dgp rev 2020/1/15 serializing
    Public Sub SerializeServerShareInfoList()

        Dim file As New System.IO.StreamWriter(CurrentConfigSpec)
        Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(List(Of ServerShareInfo)))
        XmlWriter.Serialize(file, ServerShareInfoList)
        file.Close()

    End Sub

End Class
