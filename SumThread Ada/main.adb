
with Ada.Text_IO; use Ada.Text_IO;
with Ada.Integer_Text_IO; use Ada.Integer_Text_IO;

procedure Main is
    
    task type SumTask is
        entry Start(Id : in Integer);
        entry Stop;
    end SumTask;
    
    task body SumTask is
        My_Id : Integer;
        Running : Boolean := True;
        Sum : Long_Integer := 0;
        Count : Integer := 0;
        Current_Value : Integer := 0;
    begin
        accept Start(Id : in Integer) do
            My_Id := Id;
        end Start;
        
        while Running loop
            select
                accept Stop do
                    Running := False;
                end Stop;
            else
                Sum := Sum + Long_Integer(Current_Value);
                Count := Count + 1;
                Current_Value := Current_Value + 1;
                delay 0.001;
            end select;
        end loop;
        
        Put_Line("Thread" & Integer'Image(My_Id) & 
                 ": Sum =" & Long_Integer'Image(Sum) & 
                 ", Count =" & Integer'Image(Count));
    end SumTask;
    
    -- НАЛАШТУВАННЯ
    Num_Threads : constant Integer := 4;   -- кількість потоків
    Work_Time : constant Duration := 30.0; -- час роботи в секундах
    
    Tasks : array (1..Num_Threads) of SumTask;
    
begin
    Put_Line("=== ADA MULTITHREADING PROGRAM ===");
    Put_Line("Number of threads:" & Integer'Image(Num_Threads));
    Put_Line("Work time:" & Duration'Image(Work_Time) & " sec");
    New_Line;
    
    -- Запуск всіх задач
    for I in 1..Num_Threads loop
        Tasks(I).Start(I - 1);
        Put_Line("Thread" & Integer'Image(I-1) & " started");
    end loop;
    
    -- Очікування
    delay Work_Time;
    
    -- Зупинка всіх задач
    Put_Line("Stopping threads...");
    for I in 1..Num_Threads loop
        Tasks(I).Stop;
    end loop;
    
    
    delay 0.1;
    
    New_Line;
    Put_Line("ALL THREADS FINISHED!");
end Main;