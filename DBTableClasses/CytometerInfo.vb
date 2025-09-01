Public Class CytometerInfo

    Private mCytometerName As String = ""
    Public ReadOnly Property CytometerName() As String
        Get
            Return mCytometerName
        End Get
    End Property

    Private mCytometerSerial As String = ""
    Public ReadOnly Property CytometerSerial() As String
        Get
            Return mCytometerSerial
        End Get
    End Property

    Private mCytometerDescription As String
    Public ReadOnly Property CytometerDescription() As String
        Get
            Return mCytometerDescription
        End Get
    End Property

    Private mCytometerLocation As String
    Public ReadOnly Property CytometerLocation() As String
        Get
            Return mCytometerLocation
        End Get
    End Property

    Public Sub New(name As String, serial As String, desc As String, loc As String)

        mCytometerName = name
        mCytometerSerial = serial
        mCytometerDescription = desc
        mCytometerLocation = loc

    End Sub

End Class
