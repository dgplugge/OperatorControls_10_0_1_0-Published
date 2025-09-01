Imports System.Xml
Imports System.IO

Public Class RemovableConfigStore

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
            mCurrentConfigInfo = New RemovableConfigInfo

            Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(RemovableConfigInfo))

            Dim fs As New FileStream(CurrentConfigSpec, FileMode.Open, FileAccess.Read)

            mCurrentConfigInfo = XmlWriter.Deserialize(fs)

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

    Private mCurrentConfigInfo As RemovableConfigInfo
    Public Property CurrentConfigInfo() As RemovableConfigInfo
        Get
            Return mCurrentConfigInfo
        End Get
        Set(ByVal value As RemovableConfigInfo)
            mCurrentConfigInfo = value
        End Set
    End Property

    ' dgp rev 2020/1/15 serializing
    Public Sub Serializing()

        Dim file As New System.IO.StreamWriter(CurrentConfigSpec)
        Dim XmlWriter As New System.Xml.Serialization.XmlSerializer(GetType(RemovableConfigInfo))
        XmlWriter.Serialize(file, CurrentConfigInfo)
        file.Close()

    End Sub

End Class
