Imports System.IO

' Name:     FCS File Class
' Author:   Donald G Plugge
' Date:     1/3/2013
' Purpose:  Class to handle reading, writing and manipulating FCS files

Public Class FCSFile

    Public Delegate Sub FullDataReadCompleteEventHandler(count As Int64)
    Public Event FullDataReadCompleteEvent As FullDataReadCompleteEventHandler

    Private mExists As Boolean = False
    Public ReadOnly Property Exists As Boolean
        Get
            Return mExists
        End Get
    End Property

    Private mValidFCS = Nothing
    Public ReadOnly Property ValidFCS As Boolean
        Get
            If mValidFCS Is Nothing Then mValidFCS = Exists
            Return mValidFCS
        End Get
    End Property

    Public ReadOnly Property IsFCS As Boolean
        Get
            Return Header.IsFCS
        End Get
    End Property

    Private mErrorMessage As String
    Private mFullSpec As String

    ' dgp rev 1/3/2012 
    Public ReadOnly Property FullSpec As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mHeader = Nothing

    ' dgp rev 1/3/2012 read the header
    Public ReadOnly Property Header As FCSHeader
        Get
            If mHeader Is Nothing Then
                mHeader = New FCSHeader(FullSpec)
            End If
            Return mHeader
        End Get
    End Property

    Private mDataInit As DataInit
    Private Sub PrepData()

        mDataInit = New DataInit
        Try
            mDataInit.ParameterCount = Convert.ToInt32(Header.HeaderHash("$PAR"))
            mDataInit.TotalCells = Convert.ToInt64(Header.HeaderHash("$TOT"))
            mDataInit.datatype = Header.HeaderHash("$DATATYPE")
            mDataInit.ByteSize = Convert.ToInt32(Header.HeaderHash("$P1B")) / 8
            mDataInit.Pointers = Header.Pointers
            mDataInit.FullSpec = Header.FullSpec
            mDataInit.ValidData = True
        Catch ex As Exception
            mDataInit.ValidData = False
        End Try
        mData = New FCSData(mDataInit)

    End Sub

    Public Class DataInit

        Private mValidData As Boolean = True
        Public Property ValidData As Boolean
            Get
                Return mValidData
            End Get
            Set(value As Boolean)
                mValidData = value
            End Set
        End Property
        Private mParameterCount
        Public Property ParameterCount As Integer
            Get
                Return mParameterCount
            End Get
            Set(value As Integer)
                mParameterCount = value
            End Set
        End Property
        Private mTotalCells
        Public Property TotalCells As Int64
            Get
                Return mTotalCells
            End Get
            Set(value As Int64)
                mTotalCells = value
            End Set
        End Property
        Private mDataType
        Public Property DataType As Char
            Get
                Return mDataType
            End Get
            Set(value As Char)
                mDataType = value
            End Set
        End Property
        Private mByteSize
        Public Property ByteSize As Integer
            Get
                Return mByteSize
            End Get
            Set(value As Integer)
                mByteSize = value
            End Set
        End Property

        Private mPointers
        Public Property Pointers
            Get
                Return mPointers
            End Get
            Set(value)
                mPointers = value
            End Set
        End Property
        Private mFullSpec
        Public Property FullSpec
            Get
                Return mFullSpec
            End Get
            Set(value)
                mFullSpec = value
            End Set
        End Property

    End Class

    Private mData = Nothing
    Public ReadOnly Property Data As FCSData
        Get
            If mData Is Nothing Then PrepData()
            Return mData
        End Get
    End Property

    ' dgp rev 1/3/2012 New instance
    Public Sub New(Filespec As String)

        ' make sure file exists
        If (System.IO.File.Exists(Filespec)) Then
            mExists = True
            mFullSpec = Filespec
        Else
            mErrorMessage = String.Format("No such file - {0}", Filespec)
        End If

    End Sub

End Class
