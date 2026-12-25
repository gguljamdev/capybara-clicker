using System;

// 서버 시각으로 오늘 날짜를 알려 주는 IClock 구현체
public class ServerDateClock : IClock
{
    public DateTime Today => ServerClock.Today;
}
