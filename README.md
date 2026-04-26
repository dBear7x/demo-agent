# Demo: 正弦信号生成 + 异步傅里叶分解

前后端分离 demo：ASP.NET Core Web API + MongoDB 后端，Angular 前端。默认假设 MongoDB 在 `localhost:27017`、API 在 `http://localhost:5000`、前端开发服务器在 `http://localhost:4200`。

## 先决条件

- [.NET 8 SDK](https://dotnet.microsoft.com/download)（或兼容版本）
- [Node.js 18+](https://nodejs.org/) 与 npm
- [MongoDB](https://www.mongodb.com/try/download/community) 在本地 27017 端口运行

## 1. 启动 MongoDB

确保可连接：`mongodb://localhost:27017`（与 [backend/src/Demo.Api/appsettings.json](backend/src/Demo.Api/appsettings.json) 中 `MongoDb:ConnectionString` 一致）。

## 2. 启动 API

```bash
cd backend/src/Demo.Api
dotnet run
```

- Swagger：开发环境下打开终端提示的 `http://localhost:5000/swagger`（端口以 [Properties/launchSettings.json](backend/src/Demo.Api/Properties/launchSettings.json) 为准）
- 主要端点：
  - `POST /api/signals/generate`：生成叠加正弦、写入 `signals` 集合并返回 `signalId` 与样本点
  - `POST /api/decompositions`：为指定 `signalId` 入队一次异步傅里叶分解（后台至少约 10s）
  - `GET /api/decompositions/{signalId}`：查询该信号**最新一次**分解任务（轮询以获取 `pending` / `running` / `succeeded`）

CORS 已允许 `http://localhost:4200` 等来源，见 [Program.cs](backend/src/Demo.Api/Program.cs)。

## 3. 启动 Angular

新终端中：

```bash
cd frontend
npm install
npm start
```

浏览器打开 `http://localhost:4200`：

1. 点击 **「加载」** 多次，可叠加多条曲线
2. 在图中点击曲线/图例或在右侧下拉里**选中**一条
3. 点击 **「分解」**，观察状态 **Running**（约 ≥10s），完成后为 **Succeeded**
4. 点击 **「加载分解结果」** 在下方看到 **10 个竖向子图**（对频域 bin 的掩膜 IFFT 恢复）

若 API 地址不是本机 5000，可修改 [frontend/src/app/services/demo-api.service.ts](frontend/src/app/services/demo-api.service.ts) 中的 `baseUrl`。

## 解决方案与目录

- 解决方案：[backend/Demo.sln](backend/Demo.sln)
- 后端项目：`backend/src/Demo.Api/`
- 前端：`frontend/`

## 说明

- 信号生成在 \([-2\pi, 2\pi]\) 上取 1024 点，10 个同幅正弦的角频率在离散整数上随机选取，便于 DFT/FFT 峰值与分解稳定。
- 分解在后台从队列取出任务，使用 MathNet 做 FFT，按幅值取 10 个主频点并对每个点做**谱掩膜 IFFT** 得到 10 条时域曲线（教学 demo 近似，不必与生成参数逐点一致）。
