Public Class FcsUploadTypes

    Public Enum Stage
        StageError = -1
        [Nothing] = 0
        DataOnly = 1
        UserOnly = 2
        Ready = 3
        Uploaded = 4
        Stored = 5
    End Enum

    Public Enum WorkingState
        StateError = -1
        [Nothing] = 0
        Data = 1
        User = 2
        Both = 3
    End Enum


    Public Enum StageError
        Invalid = -1
        Mismatch = -2
        CacheError = -3
        [Nothing] = 0
    End Enum

    Public Enum FCSType
        Invalid = -1
        [Nothing] = 0
        Experiment = 1
        Run = 2
    End Enum



End Class
