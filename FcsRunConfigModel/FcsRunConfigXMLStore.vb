Imports System.Xml
Imports System.IO

Public Class FcsRunConfigXMLStore

    Private mConfigInfoList As List(Of FcsRunConfigInfo)
    Public Property ConfigInfoList As List(Of FcsRunConfigInfo)
        Get
            Return mConfigInfoList
        End Get
        Set(value As List(Of FcsRunConfigInfo))
            mConfigInfoList = value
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
            ConfigInfoList = New List(Of FcsRunConfigInfo)

            Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(List(Of FcsRunConfigInfo)))

            Dim fs As New FileStream(CurrentConfigSpec, FileMode.Open, FileAccess.Read)

            ConfigInfoList = XmlWriter.Deserialize(fs)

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

    Private mCurrentConfigInfo As FcsRunConfigInfo
    Public Property CurrentConfigInfo() As FcsRunConfigInfo
        Get
            Return mCurrentConfigInfo
        End Get
        Set(ByVal value As FcsRunConfigInfo)
            mCurrentConfigInfo = value
        End Set
    End Property

    Public Sub AppendServerConfigPath(name As String, path As String)

        Dim tmp = New List(Of String)
        tmp.Add(path)
        CurrentConfigInfo = New FcsRunConfigInfo(name, tmp)
        ConfigInfoList.Add(CurrentConfigInfo)

    End Sub

    ' dgp rev 2020/1/15 serializing
    Public Sub Serializing()

        Dim file As New System.IO.StreamWriter(CurrentConfigSpec)
        Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(List(Of FcsRunConfigInfo)))
        XmlWriter.Serialize(file, ConfigInfoList)
        file.Close()

    End Sub

End Class
