@echo off

:: 添加官方远程仓库
git remote add official https://gitee.com/focus-creative-games/luban.git 2>nul

:: 获取官方 main 分支到本地临时引用
git fetch official main:refs/remotes/official/main

:: 直接合并到当前 master 分支（无需切换分支）
git merge official/main --no-edit

:: 推送
git push origin master

echo done!
pause