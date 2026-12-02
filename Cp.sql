-- https://leetcode.com/problems/exchange-seats/?envType=study-plan-v2&envId=top-sql-50
-- Write your PostgreSQL query statement below
select 
    case 
        when id % 2 = 0 then id - 1 
        when id = max(id) over() and id % 2 <> 0 then id 
        else id + 1 
    end as id,
    student
from
    Seat
order by 
    id