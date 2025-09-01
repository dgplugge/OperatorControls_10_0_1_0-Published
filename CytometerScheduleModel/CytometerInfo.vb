Public Class CytometerInfo

    Public Sub New(serial As String, PC As String, Name As String, room As String)

        mCytoSerial = serial
        mCytoPC = PC
        mCytoName = Name
        mCytoRoom = room

    End Sub

    Private mCytoSerial As String
    Public Property CytoSerial() As String
        Get
            Return mCytoSerial
        End Get
        Set(ByVal value As String)
            mCytoSerial = value
        End Set
    End Property

    Private mCytoPC As String
    Public Property CytoPC() As String
        Get
            Return mCytoPC
        End Get
        Set(ByVal value As String)
            mCytoPC = value
        End Set
    End Property

    Private mCytoName As String
    Public Property CytoName() As String
        Get
            Return mCytoName
        End Get
        Set(ByVal value As String)
            mCytoName = value
        End Set
    End Property

    Private mCytoRoom As String
    Public Property CytoRoom() As String
        Get
            Return mCytoRoom
        End Get
        Set(ByVal value As String)
            mCytoRoom = value
        End Set
    End Property

End Class
