<template>
	<view style="margin-top: 150px;">
		<u--text type="info" text="请输入后台地址" size=30></u--text>
		<u-line></u-line>
		<u-input v-model="backendUrl" type="text" placeholder="请输入后台地址" clearable></u-input>
		<u-line></u-line>
		<u-gap height="80"></u-gap>
		<u-button type="success" shape="circle" @click="saveBackendUrl" size="large"
			style="width: 200px; margin-bottom: 10px;">保存并登录</u-button>
		<u-button type="warning" shape="circle" @click="clearCache" size="large"
			style="width: 200px; margin-bottom: 10px;">清理地址缓存</u-button>
		<u-button type="primary" shape="circle" @click="printBackendUrl" size="large"
			style="width: 200px; margin-bottom: 10px;">显示配置地址</u-button>
	</view>
</template>

<script>
	import http from '../../util/http.js';

	export default {
		data() {
			return {
				backendUrl: ''
			}
		},

		methods: {
			saveBackendUrl() {
				// 将用户输入的后台地址保存到本地存储中
				uni.setStorageSync('backendUrl', this.backendUrl);

				// 重新执行http.js中的代码并更新ipAddress变量
				http.instance();
				// 跳转回登录页面
				// uni.navigateBack();
				uni.navigateTo({
					url: '/pages/login/login'
				});
			},
			clearCache() {
				// 清理本地存储中的后台地址
				uni.removeStorageSync('backendUrl');
			},
			printBackendUrl() {
				// 打印本地存储中的后台地址
				const backendUrl = uni.getStorageSync("backendUrl");
				this.$toast(backendUrl);
			}
		},
		onLoad() {
			let res = uni.getStorageSync('backendUrl');
			if (res) {
				this.backendUrl = res;
			}
		}
	}
</script>