CREATE OR ALTER PROCEDURE p_TransactionReversalGwy24
(
    @OurBranchID  DBO.BranchID,
    @DataJSON     nvarchar(MAX),
    @DateTime     datetime,
    @OperatorID   NVARCHAR(20)
)
AS
BEGIN
--SET NOCOUNT ON

    DECLARE
        @BankID           BankID,
        @WorkingDate      SmallDatetime,
        @PendingTrx       Bit,
        @IsTrxPending     Bit = 0,
        @AccountID        AccountID,
        @TrxBatchID       Varchar(8),
        @SerialID         Int,
        @OperatorNames    Names,
        @ErrorMessage     nvarchar(4000) = '',
        @SenderMobile     varchar(50)

    --FOR JSON
    DECLARE
        @EventID            Varchar(50),
        @TrxAmount          Money = 0,
        @ReferenceNo        Varchar(150),
        @ToName             Varchar(200) = null,
        @ToMobileNo         Varchar(50) = null,
        @UniqueID           Varchar(200),

        @Message            NVARCHAR(100),
        @OutputJSON         NVARCHAR(MAX),
        @Status             NVARCHAR(10),
        @ReverseTrxBatchID  nVarchar(10),
        @ReversalSUSACC     Varchar(40)

    SELECT
        @EventID     = JSON_VALUE(@DataJSON, '$.EventID'),
        @TrxAmount   = JSON_VALUE(@DataJSON, '$.TrxAmount'),
        @ReferenceNo = JSON_VALUE(@DataJSON, '$.ReferenceNo'),
        @ToName      = JSON_VALUE(@DataJSON, '$.ToName'),
        @ToMobileNo  = JSON_VALUE(@DataJSON, '$.ToMobileNo'),
        @UniqueID    = JSON_VALUE(@DataJSON, '$.UniqueID')

    IF ISNULL(@ReferenceNo, '') = '' AND ISNULL(@UniqueID, '') = ''
    BEGIN
        SELECT @ErrorMessage = 'Invalid Reference(1)'
        SELECT @Status = 99,
               @Message = 'Fail'
        GOTO END_Statement
    END

    IF ISNULL(@EventID, '') NOT IN ('REVERSAL', 'CALLBACK')
    BEGIN
        SELECT @ErrorMessage = 'Invalid Event(2)'
        SELECT @Status = 99,
               @Message = 'Fail'
        GOTO END_Statement
    END

    IF @EventID = 'REVERSAL'
    BEGIN
        IF (SELECT COUNT(AccountID) FROM t_Transaction WITH (NOLOCK)
            WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
                OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
              AND (ReversedBy IS NOT NULL OR ReversedOn IS NOT NULL)
              AND CreatedBy = @OperatorID) > 0
        BEGIN
            SELECT @ErrorMessage = 'Duplicate Record'
            SELECT @Status = '999',
                   @Message = 'Fail'
            GOTO END_Statement
        END

        IF (SELECT COUNT(AccountID) FROM t_PendingTransaction WITH (NOLOCK)
            WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
                OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
              AND (ReversedBy IS NOT NULL OR ReversedOn IS NOT NULL)
              AND CreatedBy = @OperatorID) > 0
        BEGIN
            SELECT @ErrorMessage = 'Duplicate Record'
            SELECT @Status = '999',
                   @Message = 'Fail'
            GOTO END_Statement
        END

        IF (SELECT COUNT(AccountID) FROM t_Transaction WITH (NOLOCK)
            WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
                OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
              AND ABS(Amount) = @TrxAmount
              AND CreatedBy = @OperatorID) <= 0
        BEGIN
            IF (SELECT COUNT(AccountID) FROM t_PendingTransaction WITH (NOLOCK)
                WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
                    OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
                  AND ABS(Amount) = @TrxAmount
                  AND CreatedBy = @OperatorID) <= 0
            BEGIN
                SELECT @ErrorMessage = 'Transaction Does not exist'
                SELECT @Status = '999',
                       @Message = 'Fail'
                GOTO END_Statement
            END
        END

        -----------------------------------Transaction Exists, Get the batch----------------------------------------------------
        SELECT TOP 1 @ReverseTrxBatchID = TrxBatchID
        FROM t_Transaction WITH (NOLOCK)
        WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
            OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
          AND CreatedBy = @OperatorID

        IF (ISNULL(@ReverseTrxBatchID, '') = '')
        BEGIN
            SELECT TOP 1 @ReverseTrxBatchID = TrxBatchID
            FROM t_PendingTransaction WITH (NOLOCK)
            WHERE ((ISNULL(@ReferenceNo, '') <> '' AND TrxBatchID = @ReferenceNo)
                OR (ISNULL(@ReferenceNo, '') = '' AND BREFTTrxID = @UniqueID))
              AND CreatedBy = @OperatorID

            UPDATE t_PendingTransaction WITH (ROWLOCK, UPDLOCK, HOLDLOCK)
            SET BREFTTrxID = @UniqueID
            WHERE BREFTTrxID IS NULL AND TrxBatchID = @ReverseTrxBatchID AND CreatedBy = @OperatorID
        END
        ELSE
        BEGIN
            UPDATE t_Transaction WITH (ROWLOCK, UPDLOCK, HOLDLOCK)
            SET BREFTTrxID = @UniqueID
            WHERE BREFTTrxID IS NULL AND TrxBatchID = @ReverseTrxBatchID AND CreatedBy = @OperatorID
        END
        ------------------------------------------------------------------------------------------------------------------------

        SELECT @ReversalSUSACC = AccountID
        FROM t_GLParameter WITH (NOLOCK)
        WHERE OurBranchID = @OurBranchID
          AND GLParameterID = 'REVERSALSUS'

        CREATE TABLE #TempTransaction
        (
            [TrxBatchID]       [varchar](8) NOT NULL,
            [TrxBatchSLNo]     [smallint] NULL,
            [TrxBranchID]      Varchar(12) NULL,
            [SerialID]         [int] NOT NULL,
            [OurBranchID]      Varchar(12) NOT NULL,
            [AccountTypeID]    [char](1) NOT NULL,
            [AccountID]        Varchar(40) NOT NULL,
            [ProductID]        varchar(12) NOT NULL,
            [ModuleID]         [smallint] NULL,
            [TrxCodeID]        [tinyint] NULL,
            [TrxTypeID]        [char](2) NOT NULL,
            [TrxDate]          [smalldatetime] NOT NULL,
            [ValueDate]        [smalldatetime] NOT NULL,
            [Amount]           money NOT NULL,
            [LocalAmount]      money NOT NULL,
            [TrxCurrencyID]    varchar(6) NULL,
            [TrxAmount]        money NULL,
            [ExchangeRate]     numeric(11,6) NULL,
            [MeanRate]         numeric(11,6) NULL,
            [Profit]           money NOT NULL,
            [InstrumentTypeID] [char](1) NULL,
            [ChequeID]         [int] NOT NULL,
            [ReferenceNo]      [nvarchar](150) NULL,
            [Remarks]          Varchar(255) NULL,
            [TrxDescriptionID] [nvarchar](6) NOT NULL,
            [TrxDescription]   [nvarchar](200) NULL,
            [MainGLID]         varchar(40) NOT NULL,
            [ContraGLID]       varchar(40) NULL,
            [TrxFlagID]        [char](2) NOT NULL,
            [ImageID]          [bigint] NOT NULL,
            [TrxPrinted]       [tinyint] NOT NULL,
            [IsTrxPending]     [bit] NOT NULL,
            [CreatedBy]        varchar(25) NOT NULL,
            [CreatedOn]        [smalldatetime] NULL,
            [TheirColumnID]    [nvarchar](255) NULL,
            [BREFTTrxID]       [nvarchar](200) NULL,
            [TraceNo]          varchar(100) null
        )

        DECLARE @trancount int
        SET @trancount = @@TRANCOUNT

        IF @trancount = 0
            BEGIN TRAN
        ELSE
            SAVE TRANSACTION ChannelTransfer

        BEGIN TRY
            INSERT INTO #TempTransaction([TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
            [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
            [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],[TraceNo])
            SELECT [TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
            [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
            [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],[TraceNo]
            FROM t_Transaction WITH (NOLOCK)
            WHERE TrxBatchID = @ReverseTrxBatchID
              AND CreatedBy = @OperatorID
              AND ReversedBy IS NULL AND ReversedOn IS NULL

            SET @PendingTrx = 0

            IF (SELECT COUNT(AccountID) FROM #TempTransaction) = 0
            BEGIN
                SET @PendingTrx = 1
                INSERT INTO #TempTransaction([TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],[TraceNo])
                SELECT [TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],[TraceNo]
                FROM t_PendingTransaction WITH (NOLOCK)
                WHERE TrxBatchID = @ReverseTrxBatchID
                  AND ReversedBy IS NULL AND ReversedOn IS NULL
                  AND CreatedBy = @OperatorID
            END

            IF (SELECT COUNT(AccountID) FROM #TempTransaction) = 0
            BEGIN
                SELECT @ErrorMessage = 'Reversal Transaction Does not exist'
                SELECT @Status = '999',
                       @Message = 'Fail'
                GOTO END_Statement
            END

            IF (SELECT SUM(TrxAmount) FROM #TempTransaction) <> 0
            BEGIN
                IF (SELECT SUM(Amount) FROM #TempTransaction) <> 0
                BEGIN
                    SELECT @ErrorMessage = 'Unbalanced Reversal Transaction'
                    SELECT @Status = 99,
                           @Message = 'Fail'
                    GOTO END_Statement
                END
            END

            SELECT TOP 1 @OurBranchID = OurBranchID FROM #TempTransaction

            EXEC p_GetNextTrxBatchID @BranchID = @OurBranchID,
                @NextTrxBatchID = @TrxBatchID OUTPUT
            EXEC p_GetNextTrxSerialNo @OurBranchID = @TrxBatchID,
                @NextTrxSerialNo = @SerialID OUTPUT,
                @TrxSerialTypeID = 'TR'

            IF @EventID = 'REVERSAL'
            BEGIN
                UPDATE #TempTransaction
                SET TrxBatchID = @TrxBatchID,
                    SerialID = @SerialID,
                    CreatedOn = GETDATE(),
                    TrxDescription = SUBSTRING(TrxDescription + Space(1) + 'R:' + Space(1) + TrxBatchID + Space(1), 0, 200),
                    Remarks = ' REVERSAL' + @AccountID,
                    TrxTypeID = CASE
                                    WHEN TrxTypeID = 'TC' THEN 'TD'
                                    WHEN TrxTypeID = 'TD' THEN 'TC'
                                    WHEN TrxTypeID = 'CC' THEN 'CD'
                                    WHEN TrxTypeID = 'CD' THEN 'CC'
                                    WHEN TrxTypeID = 'OD' THEN 'OC'
                                    WHEN TrxTypeID = 'BD' THEN 'BC'
                                    WHEN TrxTypeID = 'BC' THEN 'BD'
                                END,
                    TrxAmount = TrxAmount * -1,
                    Amount = Amount * -1,
                    LocalAmount = LocalAmount * -1

                UPDATE #TempTransaction
                SET AccountID = @ReversalSUSACC, ProductID = 'GL', AccountTypeID = 'G'
                WHERE AccountTypeID = 'C' AND TrxTypeID IN ('CC', 'IC', 'OC', 'Tc')

                IF @PendingTrx = 0
                BEGIN
                    INSERT INTO t_Transaction([TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                    [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                    [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],ReversedBy,ReversedOn,[TraceNo])
                    SELECT [TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                    [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                    [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],@OperatorID,SYSDATETIME(),[TraceNo]
                    FROM #TempTransaction

                    UPDATE t_Transaction WITH (ROWLOCK)
                    SET ReversedBy = @OperatorID, ReversedOn = SYSDATETIME()
                    WHERE TrxBatchID = @ReverseTrxBatchID AND ReversedBy IS NULL AND ReversedOn IS NULL
                END

                IF @PendingTrx = 1
                BEGIN
                    INSERT INTO t_PendingTransaction([TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                    [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                    [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],ReversedBy,ReversedOn,[TraceNo])
                    SELECT [TrxBatchID],[TrxBatchSLNo],[TrxBranchID],[SerialID],[OurBranchID],[AccountTypeID],[AccountID],[ProductID],[ModuleID],[TrxCodeID],[TrxTypeID],[TrxDate],[ValueDate],[Amount],
                    [LocalAmount],[TrxCurrencyID],[TrxAmount],[ExchangeRate],[MeanRate],[Profit],[InstrumentTypeID],[ChequeID],[ReferenceNo],[Remarks],[TrxDescriptionID],[TrxDescription],[MainGLID],[ContraGLID],[TrxFlagID],[ImageID],
                    [TrxPrinted],[IsTrxPending],[CreatedBy],[CreatedOn],[TheirColumnID],[BREFTTrxID],@OperatorID,SYSDATETIME(),[TraceNo]
                    FROM #TempTransaction

                    UPDATE t_PendingTransaction WITH (ROWLOCK)
                    SET ReversedBy = @OperatorID, ReversedOn = SYSDATETIME()
                    WHERE TrxBatchID = @ReverseTrxBatchID AND ReversedBy IS NULL AND ReversedOn IS NULL
                END

                SELECT TOP 1 @OurBranchID = TMP.OurBranchID, @AccountID = TMP.AccountID, @WorkingDate = TrxDate,
                    @OperatorNames = dbo.f_GetUserName(@OperatorID), @ToMobileNo = AC.Mobile, @ToName = AC.Name
                FROM #TempTransaction TMP
                INNER JOIN t_AccountCustomer AC WITH (NOLOCK)
                    ON TMP.OurBranchID = AC.OurBranchID
                    AND TMP.AccountID = AC.AccountID
                WHERE TMP.AccountTypeID = 'C'
            END

            IF @trancount = 0
                COMMIT TRAN

            SELECT @Status = '000',
                   @Message = 'Success'
            SELECT @OutputJSON =
            (
                SELECT
                    @Status AS Status,
                    (
                        SELECT 'REVERSAL BATCHID:  SUCCESSFUL.' AS Response,
                               @TrxBatchID AS TrxBatchID
                        FOR JSON PATH
                    ) AS Details
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
            )
            GOTO END_Finish
        END TRY
        BEGIN CATCH
            IF @trancount = 0
                ROLLBACK TRAN
            ELSE
                ROLLBACK TRAN ChannelTransfer

            SELECT @ErrorMessage = CAST(ERROR_MESSAGE() AS VARCHAR(2000)) + ' Line ' + CAST(ERROR_LINE() AS VARCHAR(2000)) + ' Procedure  ' + CAST(ERROR_PROCEDURE() AS VARCHAR(2000))
            PRINT @ErrorMessage
            SELECT @Status = '999',
                   @Message = 'Fail'
            GOTO END_Statement
        END CATCH
    END

END_Statement:
    BEGIN
        SELECT @OutputJSON = @ErrorMessage
        EXEC p_OutputJSON @OutputJSON = @OutputJSON OUTPUT
    END

END_Finish:
    BEGIN
        SELECT @Message AS Message, @Status AS Status, @OutputJSON AS OutputJSON
    END
END