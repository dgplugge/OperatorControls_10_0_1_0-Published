Public Class DivaTubeTimeInfo

    Private mTubeNode As System.Xml.XmlElement
    Public ReadOnly Property TubeNode() As System.Xml.XmlElement
        Get
            Return mTubeNode
        End Get
    End Property

    Private mStartTime As DateTime
    Public ReadOnly Property StartTime() As DateTime
        Get
            Return mStartTime
        End Get
    End Property

    Private mEndTime As DateTime
    Public ReadOnly Property EndTime() As DateTime
        Get
            Return mEndTime
        End Get
    End Property

    Private mDurationSeconds As Long
    Public ReadOnly Property DurationSeconds() As Long
        Get
            Return mDurationSeconds
        End Get
    End Property

    Private mTubeName As String
    Public ReadOnly Property TubeName() As String
        Get
            Return mTubeName
        End Get
    End Property

    Private mFileName As String
    Public ReadOnly Property FileName() As String
        Get
            Return mFileName
        End Get
    End Property


    Public Sub New(node As System.Xml.XmlElement)

        mTubeNode = node
        'For Each item In node
        '    Dim info = item
        '    Dim info2 = item.GetType
        'Next
        Dim info5 As System.Xml.XmlNodeList = node.GetElementsByTagName("data_filename")
        mFileName = info5.Item(0).FirstChild.Value

        Dim info3 As System.Xml.XmlNodeList = node.GetElementsByTagName("data_begin_date")
        If Not info3.Count = 0 Then
            mStartTime = info3.Item(0).FirstChild.Value
            Dim info4 As System.Xml.XmlNodeList = node.GetElementsByTagName("data_end_date")
            mEndTime = info4.Item(0).FirstChild.Value

            mDurationSeconds = DateDiff(DateInterval.Second, mStartTime, mEndTime)
        Else
            mDurationSeconds = 0
        End If


    End Sub

End Class
