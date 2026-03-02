自己编写WinForm简单的通讯项目，这里记录一些关键的业务代码

起手思路：首先我想初步实现TcpClient功能，结合之前学的知识使用Socket来实现连接

# 项目重点功能截图
<img width="2396" height="1179" alt="image" src="https://github.com/user-attachments/assets/ef9338a2-04b5-4125-9559-f509f93b2b4e" />
采集的数据默认是byte，这里开了模拟采集数据，模拟一些假数据传给HSL来体现图表功能，下图是开启了滚动显示的视觉效果
<img width="1367" height="868" alt="image" src="https://github.com/user-attachments/assets/777d8020-0337-4065-95fa-ccc0e406e826" />

## CustomS7Net 项目总结

### 项目概述

这是一个 Windows Forms 工业通信工具 ，主要用于工业自动化领域的设备通信和数据监控。

### 技术栈

核心框架：

- .NET Framework 4.8

- WinForm

- 主要依赖库：

  - HslCommunication (12.0.2)

  - S7Netplus (0.20.0)

  - SunnyUI (3.9.2)

  - HZH_Controls (1.5.0) 

  - ScottPlot (4.1.74)

  - SkiaSharp (3.119.0)

  - Newtonsoft.Json (13.0.1) - JSON序列化/反序列化

### 主要功能模块

项目采用模块化设计，包含4个主要通信功能页面：

| 模块          | 功能描述                                              |
| ------------- | ----------------------------------------------------- |
| S7NetPage     | 西门子S7系列PLC通信，数据采集、实时绘图、模拟数据生成 |
| ModbusPage    | Modbus RTU协议通信，用于与称重设备等Modbus设备通信    |
| TcpClientPage | 支持连接TCP服务器并收发数据                           |
| TcpServerPage | 支持监听客户端连接并收发数据                          |

### 连接层设计

所有通信功能都封装在 Connection 目录下：

- S7NetConnect.cs - S7 PLC连接管理
- ModbusConnect.cs - Modbus连接管理
- MyTcpClient.cs - TCP客户端封装
- MyTcpServer.cs - TCP服务器封装

### 项目架构特点

1. 异步编程 - 大量使用 async/await 和 Task 避免UI阻塞
2. 回调机制 - 使用 Action 委托实现跨层通信
3. CancellationToken - 完善的任务取消机制
4. 模块化设计 - 各功能独立封装，易于维护和扩展

