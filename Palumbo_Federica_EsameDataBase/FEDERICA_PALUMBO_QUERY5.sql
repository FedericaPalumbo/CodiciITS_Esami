--5. Determinare il periodo con maggior numero di viaggi pianificati
CREATE OR ALTER FUNCTION PeriodoConPiuViaggiPianificati ()
RETURNS @tbl TABLE (
    Giorno date,
    NumeroViaggi int
)
AS
BEGIN
    DECLARE @DataMin date;
    DECLARE @DataMax date;
    DECLARE @GiornoCorrente date;

    -- Trovo il range di date dei viaggi
    SELECT @DataMin = MIN(GiornoPartenza),
           @DataMax = MAX(GiornoArrivo)
    FROM tblViaggi;

    SET @GiornoCorrente = @DataMin;

    -- Tabella temporanea per conteggi (
    DECLARE @Temp TABLE (
        Giorno date,
        NumViaggi int
    );

    -- Inizio un ciclo while che va a gestire ogni giorno del periodo coperto dai viaggi
    WHILE @GiornoCorrente <= @DataMax  -- inizio il ciclo continua finchè il giorno analizzato è <= alla data di arrivo (DataMax)
    BEGIN
        INSERT INTO @Temp (Giorno, NumViaggi)
        SELECT @GiornoCorrente,
               COUNT(*)   --Qua conto quanti viaggi ci sono complessivamente nel giorno x
        FROM tblViaggi
        WHERE @GiornoCorrente >= GiornoPartenza AND @GiornoCorrente <= GiornoArrivo;

        SET @GiornoCorrente = DATEADD(DAY, 1, @GiornoCorrente); --identico all' i++ di C#
    END --fine ciclo

    -- Ora inserisco nella tabella risultato SOLO i giorni col numero massimo di viaggi
    INSERT INTO @tbl (Giorno, NumeroViaggi)
    SELECT Giorno, NumViaggi
    FROM @Temp
    WHERE NumViaggi = (SELECT MAX(NumViaggi) FROM @Temp);  --Clausula che va a selezionare i giorni MAX

    RETURN
END
GO

SELECT * from PeriodoConPiuViaggiPianificati ()