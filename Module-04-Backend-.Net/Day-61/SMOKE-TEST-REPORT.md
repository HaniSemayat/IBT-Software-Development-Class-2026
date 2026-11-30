# Day 61 – JWT Authentication Smoke Test Report

Date: 2026-12-01 00:08:33

| Test | Expected | Actual |
|---|---:|---:|
| Anonymous order | 401 | 401 |
| Customer login | 200 | 200 |
| Authorized order | Not 401/403 | 200 |
| Refresh rotation | 200 | 200 |
| Old refresh reuse | 401 | 401 |
| Refresh family revoked | 401 | 401 |
| Logout | 204 | 204 |
| Refresh after logout | 401 | 401 |
| Access token after logout | Not 401/403 | 200 |
